## Configuration
PluralKit is configured via a `config.json` file in the bot's working directory (or passed via `--config <path>`). An example file is available at `config.example.json`.

Environment variables and command-line arguments can also be used as overrides if needed.

### Minimum `config.json` Example:
```json
{
  "Bot": {
    "Token": "YOUR_BOT_TOKEN",
    "ClientId": 123456789012345678
  },
  "Database": "Host=localhost;Port=5432;Username=pluralkit;Password=pluralkit;Database=pluralkit",
  "RedisAddr": "127.0.0.1:6379"
}
```

The minimum configuration needed for the bot to function includes:
- **`Bot:Token`**: the bot token to connect with
- **`Bot:ClientId`**: the user ID of the bot's account, used for permissions and the invite link
- **`Database`**: the URI of the PostgreSQL database to connect to (in [ADO.NET Npgsql format](https://www.connectionstrings.com/npgsql/))
- **`RedisAddr`**: the `host:port` of the Redis database to connect to

**When using Nix, the Database URI Username, Password, and Database fields must match what the database was setup with in the `flake.nix` file!**


### Available Configuration Values:

| Name                                       | Description                                                                                                                                                                                                              | Rust Equivalent (if applicable)                             |
| ------------------------------------------ | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ | ----------------------------------------------------------- |
| **`PluralKit__Api__ClientId`**             | the ID of the bot's user account, used for OAuth with Fluxer                                                                                                                                                            | *`pluralkit__discord__client_id`*                           |
| **`PluralKit__Api__ClientSecret`**         | the client secret of the application, used for OAuth with Fluxer                                                                                                                                                        | *`pluralkit__discord__client_secret`*                       |
| **`PluralKit__Api__TrustAuth`**            | boolean used to determine if the API should trust upstream to provide it the system id of the authenticated user                                                                                                         |                                                             |
| **`PluralKit__Api__LocalOnly`**            | boolean used to make the API listen on localhost only; use it with `TrustAuth` when the Rust `api` runs next to it |
| **`PluralKit__Bot__AdminRole`**            | Fluxer role ID used to determine if a user can use `pk;admin` commands                                                                                                                                                  |                                                             |
| **`PluralKit__Bot__AvatarServiceUrl`**     | the URL of the avatar service                                                                                                                                                                                            |                                                             |
| **`PluralKit__Bot__ClientId`**             | the ID of the bot's user account, used for calculating the bot's own permissions and for the link in `pk;invite`.                                                                                                        | *`pluralkit__discord__client_id`*                           |
| **`PluralKit__Bot__Cluster__TotalShards`** | the total number of shards                                                                                                                                                                                               | *`pluralkit__discord__cluster__total_shards`*               |
| **`PluralKit__Bot__DisableGateway`**       | (deprecated) boolean used to enable or disable the inbuilt gateway functions, should be true if using Rust `gateway`                                                                                                     |                                                             |
| **`PluralKit__Bot__DiscordBaseUrl`**       | the base Fluxer API url used for HTTP API requests (e.g. `https://api.fluxer.app/v1` or auto-discovered via `FluxerInstanceUrl`)                                                                             | *`pluralkit__discord__api_base_url`*                        |
| **`PluralKit__Bot__FluxerInstanceUrl`**    | base origin URL of a self-hosted Fluxer instance (e.g. `https://chat.example.com`). Automatically resolves endpoints from `/.well-known/fluxer`                                                                         |                                                             |
| **`PluralKit__Bot__GatewayUrl`**          | custom WebSocket Gateway URL to connect to (e.g. `wss://gateway.chat.example.com` or auto-discovered via `FluxerInstanceUrl`)                                                                                           | *`pluralkit__discord__gateway_proxy_url`*                    |
| **`PluralKit__Bot__WebClientBaseUrl`**    | base web client URL used for generating message jump links (e.g. `https://chat.example.com` or `https://web.fluxer.app`)                                                                                                 |                                                             |
| **`PluralKit__Bot__InviteBaseUrl`**       | base URL used for generating the bot invite link via `pk;invite` (e.g. `https://chat.example.com/oauth2/authorize`)                                                                                                       |                                                             |
| **`PluralKit__Bot__EventAwaiterTarget`**   | the target bind address used to receive bot-instance specific events (such as interactive prompts/menus) from `gateway` over http -- value should generally be `source-addr`.                                            |                                                             |
| **`PluralKit__Bot__HttpCacheUrl`**         | the URL of the http cache to use, as of now, the `gateway` service                                                                                                                                                       |                                                             |
| **`PluralKit__Bot__HttpListenerAddr`**     | the base bind address (use `allv4v6` instead of `::` if you want to also bind to `0.0.0.0`)                                                                                                                              |                                                             |
| **`PluralKit__Bot__Token`**                | the Fluxer bot token to connect with                                                                                                                                                                                    | *`pluralkit__discord__bot_token`*                           |
| **`PluralKit__Database`**                  | the URI of the database to connect to (in [ADO.NET Npgsql format](https://www.connectionstrings.com/npgsql/))                                                                                                            | *`pluralkit__db__data_db_uri`* (diff formatting)            |
| **`PluralKit__MessagesDatabase`**          | the URI of the database for message storage to connect to (in [ADO.NET Npgsql format](https://www.connectionstrings.com/npgsql/))                                                                                        | *`pluralkit__db__messages_db_uri`* (diff formatting)        |
| **`PluralKit__RedisAddr`**                 | the `host:port` of a Redis database to connect to                                                                                                                                                                        | *`pluralkit__db__data_redis_addr`* (diff formatting)        |
| **`PluralKit__DispatchProxyToken`**        | the token used to authenticate with the dispatch proxy service                                                                                                                                                           |                                                             |
| **`PluralKit__DispatchProxyUrl`**          | the URL of the dispatch proxy service                                                                                                                                                                                    |                                                             |
| **`PluralKit__ConsoleLogLevel`**           | the minimum [log level](https://learn.microsoft.com/en-us/dotnet/api/microsoft.extensions.logging.loglevel?view=net-9.0-pp) used for logging                                                                             |                                                             |
| **`PluralKit__InfluxUrl`**                 | the URL to an [InfluxDB](https://www.influxdata.com/products/influxdb-overview/) server to report aggregate statistics to. An example of these stats can be seen on [the public stats page](https://stats.pluralkit.me). |                                                             |
| **`PluralKit__InfluxDb`**                  | the name of an InfluxDB database to report statistics to. If either this field or `PluralKit.InfluxUrl` are absent, InfluxDB reporting will be disabled.                                                                 |                                                             |
| **`PluralKit__SentryUrl`**                 | the [Sentry](https://sentry.io/welcome/) client key/DSN to report runtime errors to. If absent, disables Sentry integration.                                                                                             |                                                             |
| **`PluralKit__Bot__Prefixes__0`**          | A custom prefix to use instead of `pk;`, add additional entries replacing 0 with n for more prefixes                                                                                                                     | *`pluralkit__discord__bot_prefix_for_gateway`* (only first) |

### Connecting to a Self-Hosted Fluxer Instance

PluralKit can run against a self-hosted [Fluxer](https://docs.fluxer.app/http-api/) instance.

#### 1. Automatic Discovery (Recommended)
Set `PluralKit__Bot__FluxerInstanceUrl` to your Fluxer instance's base domain:
```bash
PluralKit__Bot__Token="your_fluxer_bot_token"
PluralKit__Bot__ClientId=123456789012345678
PluralKit__Bot__FluxerInstanceUrl="https://chat.example.com"
```
On startup, PluralKit queries `https://chat.example.com/.well-known/fluxer` and automatically configures:
- REST API endpoint (`endpoints.api_public` + `/v1`)
- WebSocket Gateway URL (`endpoints.gateway`)
- Web client URL for jump links (`endpoints.app`)
- Invite link URL (`endpoints.app/oauth2/authorize`)

#### 2. Manual Configuration
You can also override or provide the endpoints explicitly without automatic discovery:
```bash
PluralKit__Bot__Token="your_fluxer_bot_token"
PluralKit__Bot__ClientId=123456789012345678
PluralKit__Bot__DiscordBaseUrl="https://api.chat.example.com/v1"
PluralKit__Bot__GatewayUrl="wss://gateway.chat.example.com"
PluralKit__Bot__WebClientBaseUrl="https://chat.example.com"
PluralKit__Bot__InviteBaseUrl="https://chat.example.com/oauth2/authorize"
```

