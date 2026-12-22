<script lang="ts">
    import { Container, Row, Col } from 'sveltestrap';
    import { onMount } from 'svelte';

    import api from '../api';

    let text = "Loading...";
    
    onMount(async () =>
    {
        const params = new URLSearchParams(window.location.search);
        const paramkeys = [...params.keys()];
        if (paramkeys.includes("code"))
        {
            const state = sessionStorage.getItem("pk-login-state");
            sessionStorage.removeItem("pk-login-state");
            if (!state || params.get("state") !== state) {
                text = "Error: this login was not started from this page, please try again.";
                return;
            }

            let res: any;
            try {
                res = await api().private.fluxer.callback.post({ data: { code: params.get("code"), redirect_domain: window.location.origin } });
            } catch(e) {
                text = "Error: " + (e.data?.error ?? e.message ?? "could not log in");
                return;
            }
            localStorage.setItem("pk-token", res.token);
            localStorage.setItem("pk-user", JSON.stringify(res.system));
            localStorage.setItem("pk-config", JSON.stringify(res.config));
            window.location.href = window.location.origin;
        }
        else
        {
            text = "Error: " + (params.get("error_description") ?? params.get("error") ?? "no login code received");
        }
    });
</script>

<Container>
    <Row>
        <Col class="mx-auto" xs={12} lg={11} xl={10}>
                {text}
        </Col>
    </Row>
</Container>