import config from '../config';

const resizeMedia = (
  mediaURL: string,
  dimensions?: number[],
  format?: string,
) => {
  // only attachments on the Fluxer instance can be resized
  if (!mediaURL.startsWith(`${config.mediaUrl}/attachments/`)) return mediaURL;

  const url = new URL(mediaURL);
  url.searchParams.set('width', `${dimensions?.[0] ?? 256}`);
  url.searchParams.set('height', `${dimensions?.[1] ?? dimensions?.[0] ?? 256}`);
  url.searchParams.set('format', format ?? 'webp');
  return url.toString();
}

export default resizeMedia
