# PluralKit-fluxer
PluralKit-fluxer is a fork of the PluralKit bot meant for plural communities on Fluxer. It has features like message proxying through webhooks, switch tracking, system and member profiles, and more.

**Do you just want to add PluralKit to your server? If so, you don't need any of this. Use the bot's invite link: https://web.fluxer.app/oauth2/authorize?client_id=1564128121337163776&scope=bot&permissions=137976212560



# Running
In production, we run PluralKit using Kubernetes. The configuration can be found in the infra repo.

For self-hosting, it's simpler to use Docker, with the provided [docker-compose](./docker-compose.yml) file.

Copy `config.json.sample` to `config.json` and fill in the bot token and client ID. For a self-hosted Fluxer instance, set `FluxerInstanceUrl` to its address.

If you want to use `pk;admin` commands (to raise member limits and such), set `AdminRole` in `config.json` to a Fluxer role ID.

*If you didn't clone the repository with submodules, run `git submodule update --init` first to pull the required submodules.*
Run `docker compose build`, then `docker compose up -d`.

To view logs, use `docker compose logs`.

Postgres data is stored in a `pluralkit_data` [Docker volume](https://docs.docker.com/engine/storage/volumes/).

## Web dashboard
The dashboard is optional. Create a `.env` file next to `docker-compose.yml`:

```
CLIENT_ID=<the bot's client ID>
CLIENT_SECRET=<the application's client secret>
API_URL=https://pk-api.example.com
FLUXER_URL=https://chat.example.com
FLUXER_API_URL=https://chat.example.com/api/v1
FLUXER_MEDIA_URL=https://chat.example.com/media
```

`API_URL` is the address browsers use to reach the `api` service (port 5000). The dashboard itself listens on port 8080. Leave out the three `FLUXER_*` lines to use the official Fluxer instance.

In the Fluxer application's settings, add `https://<dashboard address>/login/fluxer` as a redirect URI. Without a client ID, users can still log in with the token from `pk;token`.

Set `DashboardBaseUrl` in `config.json` to the dashboard's address so the bot links to it, then run `docker compose --profile dashboard up -d`.

# Development
See [the dev-docs/ directory](./dev-docs/README.md)

# User documentation
See [the docs/ directory](./docs/README.md)

# License
With the exception of the Myriad library, this project is licensed under the GNU Affero General Public License, Version 3. The license text can be found in the COPYING file.

Licensing information for the Myriad library can be found in the library's COPYING file.
