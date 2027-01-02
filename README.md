# MCP Server for Campus App

An MCP server that lets an AI client ask questions about [Campus App](https://github.com/ErayKoksoy/CampusApp-for-MCP) on behalf of the signed-in student.

**Tech stack:** .NET 10, ASP.NET Core and the C# MCP SDK.

## Tools

**Student tools** use your own or student-only data and need your permission.

| Tool | What it does |
|---|---|
| `get_next_lesson` | Returns the next lesson of the signed-in student: time, classroom and teacher |
| `get_week_schedule` | Lesson schedule for a whole week |
| `get_deadlines` | Deadlines of the signed-in student |
| `get_notifications` | Latest notifications of the signed-in student |
| `get_absences` | Teachers who are currently absent |

**Campus tools** only show public information.

| Tool | What it does |
|---|---|
| `get_menu` | Student restaurants and their menu, with a vegan/veggie filter |
| `get_events` | Upcoming events |
| `get_news` | Campus news |
| `get_campus_info` | Campuses and buildings |
| `get_departments` | Departments |
| `get_student_deals` | Student discounts |
| `get_jobs` | Student jobs, internships and jobs |
| `get_student_clubs` | Student clubs |

## Getting started

You need the .NET 10 SDK and a running Campus App.

1. Store the client secret. Use the same value as `MCP_CLIENT_SECRET` in Campus App:

   ```
   dotnet user-secrets set "Rise:ClientSecret" "<value>" --project src/MCP-CampusApp
   ```

2. Start the server:

   ```
   dotnet run --project src/MCP-CampusApp
   ```

The server listens on `http://localhost:5100/mcp`.

## Testing with MCP Inspector

The Inspector has to trust the local HTTPS certificate. In PowerShell:

```powershell
dotnet dev-certs https --export-path "$env:USERPROFILE\aspnet-dev.pem" --format PEM
$env:NODE_EXTRA_CA_CERTS = "$env:USERPROFILE\aspnet-dev.pem"
npx @modelcontextprotocol/inspector
```

In the Inspector:

1. Server URL: `http://localhost:5100/mcp` (Streamable HTTP).
2. OAuth client ID: `mcp-inspector`.
3. Connect, sign in to Campus App and allow access.
4. Run `get_next_lesson`.

If the consent screen does not list every right or staying signed in, set the scope to `lessons.read deadlines.read notifications.read absences.read offline_access`.

## Security

The AI client gets access on behalf of one student, and only as far as that student allows.

### Signing in

- OAuth 2.0 authorization code flow with PKCE. The AI client never sees the password.
- A consent screen shows what the app asks for. Only that screen can send the answer (CSRF protection).
- Campus App only sends the user back to registered addresses, and the login page only redirects within Campus App.

### On this server

- Requests without a valid token are refused, and the client is told where to sign in.
- A token is only accepted if Campus App signed it, it is an access token, it is meant for this server and it has not expired (30 seconds of slack).
- The user's token is never passed on to the API.

### Between this server and Campus App

- Token exchange: this server signs in with its own secret and swaps the user's token for one meant for the API.
- Only tokens meant for this server can be exchanged.
- The secret is kept in .NET user secrets here and in `.env` in Campus App, not in the source code.

### On the API

- Tokens meant for anything else are refused.
- Every kind of student data has its own scope: `lessons.read`, `deadlines.read`, `notifications.read` and `absences.read`.
- Only the read routes behind these tools accept tokens. Nothing can be changed with a token.

### Data and token lifetime

- No tool takes a student number as input. The student comes from the token, so one student cannot ask for another's data.
- Access tokens are valid for 5 minutes, refresh tokens for 14 days. The API token gets no refresh token.
- The account is checked again every time a token is refreshed.
- This server has no database access.

### Not covered yet

The setup runs locally with development certificates. Signing out of Campus App does not revoke refresh tokens, and consent is asked at every new sign-in.

## How the AI gets your lesson

```mermaid
flowchart LR
    A[You ask] --> B[Campus App<br>log in and Allow]
    B -->|token 1 + refresh token| C[AI app<br>Inspector for now]
    C -->|token 1| D[MCP server<br>checks token 1]
    D -->|token 1| E[Campus App<br>swaps it for token 2]
    E -->|MCP server uses token 2| F[Campus App API<br>only your lesson]
```

| Key | What it is for | Valid |
|---|---|---|
| Token 1 | Only to get into the MCP server | 5 minutes |
| Refresh token | Gets a new token 1 without logging in again | 14 days |
| Token 2 | Only for the Campus App API, to get your lesson | short |
