// filled in by main.go when the page is served; the VITE_* variables are for "yarn dev"
interface DashboardConfig {
    apiUrl: string;
    fluxerUrl: string;
    mediaUrl: string;
    clientId: string;
}

const served: Partial<DashboardConfig> = (window as any).pluralkitConfig ?? {};
const env = import.meta.env;

const fluxerUrl = served.fluxerUrl || env.VITE_FLUXER_URL || "https://web.fluxer.app";

const config: DashboardConfig = {
    apiUrl: served.apiUrl || env.VITE_API_URL || "http://localhost:5000",
    fluxerUrl,
    mediaUrl: served.mediaUrl || env.VITE_FLUXER_MEDIA_URL || "https://fluxerusercontent.com",
    clientId: served.clientId || env.VITE_CLIENT_ID || "",
};

export default config;
