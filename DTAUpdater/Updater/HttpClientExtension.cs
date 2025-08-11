using Rampastring.Tools;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace DTAUpdater.Updater
{
    public static class HttpClientExtension
    {
        public static async Task<bool> DownloadFileAsyncWithProgress(
            this HttpClient httpClient,
            string url,
            string destinationPath,
            Action<int> progressCallback,
            Action completedCallback,
            CancellationToken ct = default)
        {
            try
            {
                using (var response = await httpClient.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, ct))
                {
                    response.EnsureSuccessStatusCode();

                    var totalBytes = response.Content.Headers.ContentLength ?? -1L;
                    long totalRead = 0;

                    using (var contentStream = await response.Content.ReadAsStreamAsync())
                    using (var fileStream = new FileStream(destinationPath, FileMode.Create, FileAccess.Write, FileShare.None, 8192, true))
                    {
                        byte[] buffer = new byte[8192];
                        int bytesRead;

                        while ((bytesRead = await contentStream.ReadAsync(buffer, 0, buffer.Length, ct)) > 0)
                        {
                            await fileStream.WriteAsync(buffer, 0, bytesRead, ct);
                            totalRead += bytesRead;

                            if (totalBytes > 0 && progressCallback != null)
                            {
                                int percent = (int)((double)totalRead / totalBytes * 100);
                                progressCallback(percent);
                            }
                        }

                        await fileStream.FlushAsync(ct);
                    }

                    completedCallback?.Invoke();
                    return true;
                }
            }
            catch (OperationCanceledException)
            {
                Logger.Log("Download was canceled.");
                return false;
            }
            catch (Exception ex)
            {
                Logger.Log($"Error downloading file: {ex.Message}");
                return false;
            }
        }
    }
}
