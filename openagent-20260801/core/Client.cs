// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

using Tea;
using Tea.Utils;

using AlibabaCloud.SDK.OpenAgent20260801.Models;

namespace AlibabaCloud.SDK.OpenAgent20260801
{
    public class Client : AlibabaCloud.OpenApiClient.Client
    {

        public Client(AlibabaCloud.OpenApiClient.Models.Config config): base(config)
        {
            this._productId = "OpenAgent";
            AlibabaCloud.GatewayPop.Client gatewayClient = new AlibabaCloud.GatewayPop.Client();
            this._spi = gatewayClient;
            this._endpointRule = "regional";
            CheckConfig(config);
            this._endpoint = GetEndpoint("openagent", _regionId, _endpointRule, _network, _suffix, _endpointMap, _endpoint);
        }


        public string GetEndpoint(string productId, string regionId, string endpointRule, string network, string suffix, Dictionary<string, string> endpointMap, string endpoint)
        {
            if (!AlibabaCloud.TeaUtil.Common.Empty(endpoint))
            {
                return endpoint;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(endpointMap) && !AlibabaCloud.TeaUtil.Common.Empty(endpointMap.Get(regionId)))
            {
                return endpointMap.Get(regionId);
            }
            return AlibabaCloud.EndpointUtil.Common.GetEndpointRules(productId, regionId, endpointRule, network, suffix);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Cancels a run.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Cancels a specified run and returns the run status after the cancellation.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CancelRunRequest
        /// </param>
        /// <param name="headers">
        /// CancelRunHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CancelRunResponse
        /// </returns>
        public CancelRunResponse CancelRunWithOptions(string sessionId, string runId, CancelRunRequest request, CancelRunHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Reason))
            {
                body["reason"] = request.Reason;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.XOpenAgentIdempotencyKey))
            {
                realHeaders["X-OpenAgent-Idempotency-Key"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.XOpenAgentIdempotencyKey);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CancelRun",
                Version = "2026-08-01",
                Protocol = "HTTPS",
                Pathname = "/openapi/v1/agent/sessions/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sessionId) + "/runs/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(runId) + "/cancel",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CancelRunResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Cancels a run.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Cancels a specified run and returns the run status after the cancellation.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CancelRunRequest
        /// </param>
        /// <param name="headers">
        /// CancelRunHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CancelRunResponse
        /// </returns>
        public async Task<CancelRunResponse> CancelRunWithOptionsAsync(string sessionId, string runId, CancelRunRequest request, CancelRunHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Reason))
            {
                body["reason"] = request.Reason;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.XOpenAgentIdempotencyKey))
            {
                realHeaders["X-OpenAgent-Idempotency-Key"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.XOpenAgentIdempotencyKey);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CancelRun",
                Version = "2026-08-01",
                Protocol = "HTTPS",
                Pathname = "/openapi/v1/agent/sessions/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sessionId) + "/runs/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(runId) + "/cancel",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CancelRunResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Cancels a run.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Cancels a specified run and returns the run status after the cancellation.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CancelRunRequest
        /// </param>
        /// 
        /// <returns>
        /// CancelRunResponse
        /// </returns>
        public CancelRunResponse CancelRun(string sessionId, string runId, CancelRunRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            CancelRunHeaders headers = new CancelRunHeaders();
            return CancelRunWithOptions(sessionId, runId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Cancels a run.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Cancels a specified run and returns the run status after the cancellation.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CancelRunRequest
        /// </param>
        /// 
        /// <returns>
        /// CancelRunResponse
        /// </returns>
        public async Task<CancelRunResponse> CancelRunAsync(string sessionId, string runId, CancelRunRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            CancelRunHeaders headers = new CancelRunHeaders();
            return await CancelRunWithOptionsAsync(sessionId, runId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an attachment upload task for a session.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Creates an upload task for a single attachment in a specified session and returns the OSS direct form-based upload URL and signature parameters. To send a file to a session in a single request, you must sequentially perform OSS direct form-based upload, call FinishAttachmentsUploadTask, and then call SendMessage.</para>
        /// <h3>Attachment upload limits</h3>
        /// <para>The default configurations for session attachment uploads are as follows (the actual limits enforced by the server prevail):</para>
        /// <list type="bullet">
        /// <item><description><b>Supported image formats (lowercase file name extensions without a leading dot)</b>: <c>jpg</c>, <c>jpeg</c>, <c>png</c>, <c>bmp</c>, and <c>webp</c>.</description></item>
        /// <item><description><b>Supported document and compressed archive formats (lowercase file name extensions without a leading dot)</b>:<list type="bullet">
        /// <item><description>Text documents: <c>md</c>, <c>markdown</c>, <c>pdf</c>, <c>doc</c>, <c>docx</c>, <c>dot</c>, <c>dotx</c>, <c>docm</c>, <c>dotm</c>, <c>rtf</c>, and <c>odt</c>.</description></item>
        /// <item><description>Spreadsheets: <c>xls</c>, <c>xlsx</c>, <c>xlsm</c>, <c>csv</c>, and <c>tsv</c>.</description></item>
        /// <item><description>Presentations: <c>ppt</c>, <c>pptx</c>, <c>potx</c>, <c>pptm</c>, <c>potm</c>, and <c>ppsm</c>.</description></item>
        /// <item><description>Compressed archives: <c>zip</c>, <c>tar</c>, <c>gz</c>, <c>tgz</c>, <c>bz2</c>, and <c>xz</c>.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description><b>Maximum size of a single file</b>: <c>100 MB</c> (<c>104,857,600</c> bytes).</description></item>
        /// <item><description><b>Maximum number of attachments per session message</b>: A single message can contain up to <b>5 images</b> and <b>3 documents or compressed archive files</b>.</description></item>
        /// </list>
        /// <h3>Orchestration flow for session file upload and sending</h3>
        /// <para>To send a local file to a session and trigger processing, follow these four steps in order (perform Steps 1 to 3 for each file to be sent; if you want to send multiple files in a single message, you can include them all in the <c>attachments</c> array in Step 4 after all uploads are confirmed):</para>
        /// <ol>
        /// <item><description><b>Create an upload task (<c>CreateAttachmentsUploadTask</c>)</b>: Pass the <c>sessionId</c>, the original file name <c>sourceName</c>, and the lowercase file extension without a leading dot <c>fileExtension</c> to obtain the <c>fileId</c>, <c>workspacePath</c>, <c>uploadUrl</c>, <c>formFields</c>, and <c>expiresAt</c>. If the file extension is not allowed, the API directly returns HTTP <c>400</c> (<c>InvalidParameter.FileExtensionNotAllowed</c>).</description></item>
        /// <item><description><b>Upload the file directly to OSS (<c>HTTP POST uploadUrl</c>)</b>: Before <c>expiresAt</c> expires, send a <c>multipart/form-data</c> form upload request to <c>uploadUrl</c>. You must submit all signature key-value pairs in <c>formFields</c> as form fields exactly as they are, and place them before the binary file field <c>file</c>. This request is sent directly to OSS and does not carry Alibaba Cloud OpenAPI signature headers. A successful upload returns HTTP <c>200</c> or <c>204</c>. If the maximum size of a single file is exceeded, OSS returns HTTP <c>400</c>.</description></item>
        /// <item><description><b>Confirm upload completion (<c>FinishAttachmentsUploadTask</c>)</b>: Pass the <c>sessionId</c>, <c>fileId</c>, and the <c>sourceName</c>, <c>fileExtension</c>, and <c>workspacePath</c> that are consistent with those in Step 1 to confirm that the file has been written to the session workspace. You cannot reference the attachment in a message before completing this step.</description></item>
        /// <item><description><b>Send a message with attachments (<c>SendMessage</c>)</b>: Pass the <c>fileId</c>, <c>sourceName</c>, <c>fileExtension</c>, <c>workspacePath</c>, and message text <c>content</c> in the <c>attachments</c> list, and consume the execution progress and results through the SSE event stream. If the number of attachments in a single message exceeds the limit, HTTP <c>429</c> <c>QuotaExceeded.AttachmentCount</c> is returned.</description></item>
        /// </ol>
        /// <pre><code class="language-python">from pathlib import Path
        /// import requests
        /// def send_file_to_session(openapi_client, session_id: str, local_file_path: str, prompt: str) -&gt; None:
        ///     path = Path(local_file_path)
        ///     source_name = path.name                        # Example: &quot;report.md&quot;
        ///     file_ext = path.suffix.lstrip(&quot;.&quot;).lower()     # Example: &quot;md&quot; (lowercase, without a leading dot)
        ///     # 1. Create a session attachment upload task (POST /openapi/v1/agent/sessions/{sessionId}/attachments/upload-tasks)
        ///     create_resp = openapi_client.create_attachments_upload_task(
        ///         session_id=session_id,
        ///         body={
        ///             &quot;sourceName&quot;: source_name,
        ///             &quot;fileExtension&quot;: file_ext,
        ///         },
        ///     )
        ///     upload_task = create_resp[&quot;data&quot;]
        ///     file_id = upload_task[&quot;fileId&quot;]
        ///     workspace_path = upload_task[&quot;workspacePath&quot;]
        ///     # 2. Upload the file directly to OSS via multipart/form-data before expiresAt (no OpenAPI signature headers required)
        ///     # Note: All fields in formFields must be submitted as-is and placed before the file field (the default data + files order in requests satisfies this)
        ///     with path.open(&quot;rb&quot;) as file_obj:
        ///         oss_resp = requests.post(
        ///             upload_task[&quot;uploadUrl&quot;],
        ///             data=upload_task[&quot;formFields&quot;],
        ///             files={&quot;file&quot;: (source_name, file_obj, &quot;application/octet-stream&quot;)},
        ///             timeout=60,
        ///         )
        ///     if oss_resp.status_code not in (200, 204):
        ///         raise RuntimeError(f&quot;OSS form upload failed: HTTP {oss_resp.status_code}, {oss_resp.text}&quot;)
        ///     # 3. Confirm attachment upload completion and write to the session workspace (PUT /openapi/v1/agent/sessions/{sessionId}/attachments/upload-tasks/{fileId}/finish)
        ///     openapi_client.finish_attachments_upload_task(
        ///         session_id=session_id,
        ///         file_id=file_id,
        ///         body={
        ///             &quot;sourceName&quot;: source_name,
        ///             &quot;fileExtension&quot;: file_ext,
        ///             &quot;workspacePath&quot;: workspace_path,
        ///         },
        ///     )
        ///     # 4. Send a message with attachments and consume the SSE event stream (POST /openapi/v1/agent/sessions/{sessionId}/messages)
        ///     sse_events = openapi_client.send_message(
        ///         session_id=session_id,
        ///         body={
        ///             &quot;type&quot;: &quot;MESSAGE&quot;,
        ///             &quot;content&quot;: prompt,
        ///             &quot;attachments&quot;: [
        ///                 {
        ///                     &quot;fileId&quot;: file_id,
        ///                     &quot;sourceName&quot;: source_name,
        ///                     &quot;fileExtension&quot;: file_ext,
        ///                     &quot;workspacePath&quot;: workspace_path,
        ///                 }
        ///             ],
        ///         },
        ///     )
        ///     for event in sse_events:
        ///         if event[&quot;type&quot;] in (&quot;TEXT_MESSAGE_CONTENT&quot;, &quot;TEXT_MESSAGE_CHUNK&quot;):
        ///             print(event.get(&quot;delta&quot;, &quot;&quot;), end=&quot;&quot;, flush=True)
        ///         elif event[&quot;type&quot;] == &quot;RUN_ERROR&quot;:
        ///             raise RuntimeError(f&quot;Run error: {event.get(\\&quot;code\\&quot;)} - {event.get(\\&quot;message\\&quot;)}&quot;)
        ///         elif event[&quot;type&quot;] == &quot;RUN_FINISHED&quot;:
        ///             # outcome.type being &quot;success&quot; indicates completion; if it is &quot;interrupt&quot;, continue replying according to the interrupt protocol
        ///             break
        /// </c></pre>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateAttachmentsUploadTaskRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateAttachmentsUploadTaskResponse
        /// </returns>
        public CreateAttachmentsUploadTaskResponse CreateAttachmentsUploadTaskWithOptions(string sessionId, CreateAttachmentsUploadTaskRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FileExtension))
            {
                body["fileExtension"] = request.FileExtension;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SourceName))
            {
                body["sourceName"] = request.SourceName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateAttachmentsUploadTask",
                Version = "2026-08-01",
                Protocol = "HTTPS",
                Pathname = "/openapi/v1/agent/sessions/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sessionId) + "/attachments/upload-tasks",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateAttachmentsUploadTaskResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an attachment upload task for a session.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Creates an upload task for a single attachment in a specified session and returns the OSS direct form-based upload URL and signature parameters. To send a file to a session in a single request, you must sequentially perform OSS direct form-based upload, call FinishAttachmentsUploadTask, and then call SendMessage.</para>
        /// <h3>Attachment upload limits</h3>
        /// <para>The default configurations for session attachment uploads are as follows (the actual limits enforced by the server prevail):</para>
        /// <list type="bullet">
        /// <item><description><b>Supported image formats (lowercase file name extensions without a leading dot)</b>: <c>jpg</c>, <c>jpeg</c>, <c>png</c>, <c>bmp</c>, and <c>webp</c>.</description></item>
        /// <item><description><b>Supported document and compressed archive formats (lowercase file name extensions without a leading dot)</b>:<list type="bullet">
        /// <item><description>Text documents: <c>md</c>, <c>markdown</c>, <c>pdf</c>, <c>doc</c>, <c>docx</c>, <c>dot</c>, <c>dotx</c>, <c>docm</c>, <c>dotm</c>, <c>rtf</c>, and <c>odt</c>.</description></item>
        /// <item><description>Spreadsheets: <c>xls</c>, <c>xlsx</c>, <c>xlsm</c>, <c>csv</c>, and <c>tsv</c>.</description></item>
        /// <item><description>Presentations: <c>ppt</c>, <c>pptx</c>, <c>potx</c>, <c>pptm</c>, <c>potm</c>, and <c>ppsm</c>.</description></item>
        /// <item><description>Compressed archives: <c>zip</c>, <c>tar</c>, <c>gz</c>, <c>tgz</c>, <c>bz2</c>, and <c>xz</c>.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description><b>Maximum size of a single file</b>: <c>100 MB</c> (<c>104,857,600</c> bytes).</description></item>
        /// <item><description><b>Maximum number of attachments per session message</b>: A single message can contain up to <b>5 images</b> and <b>3 documents or compressed archive files</b>.</description></item>
        /// </list>
        /// <h3>Orchestration flow for session file upload and sending</h3>
        /// <para>To send a local file to a session and trigger processing, follow these four steps in order (perform Steps 1 to 3 for each file to be sent; if you want to send multiple files in a single message, you can include them all in the <c>attachments</c> array in Step 4 after all uploads are confirmed):</para>
        /// <ol>
        /// <item><description><b>Create an upload task (<c>CreateAttachmentsUploadTask</c>)</b>: Pass the <c>sessionId</c>, the original file name <c>sourceName</c>, and the lowercase file extension without a leading dot <c>fileExtension</c> to obtain the <c>fileId</c>, <c>workspacePath</c>, <c>uploadUrl</c>, <c>formFields</c>, and <c>expiresAt</c>. If the file extension is not allowed, the API directly returns HTTP <c>400</c> (<c>InvalidParameter.FileExtensionNotAllowed</c>).</description></item>
        /// <item><description><b>Upload the file directly to OSS (<c>HTTP POST uploadUrl</c>)</b>: Before <c>expiresAt</c> expires, send a <c>multipart/form-data</c> form upload request to <c>uploadUrl</c>. You must submit all signature key-value pairs in <c>formFields</c> as form fields exactly as they are, and place them before the binary file field <c>file</c>. This request is sent directly to OSS and does not carry Alibaba Cloud OpenAPI signature headers. A successful upload returns HTTP <c>200</c> or <c>204</c>. If the maximum size of a single file is exceeded, OSS returns HTTP <c>400</c>.</description></item>
        /// <item><description><b>Confirm upload completion (<c>FinishAttachmentsUploadTask</c>)</b>: Pass the <c>sessionId</c>, <c>fileId</c>, and the <c>sourceName</c>, <c>fileExtension</c>, and <c>workspacePath</c> that are consistent with those in Step 1 to confirm that the file has been written to the session workspace. You cannot reference the attachment in a message before completing this step.</description></item>
        /// <item><description><b>Send a message with attachments (<c>SendMessage</c>)</b>: Pass the <c>fileId</c>, <c>sourceName</c>, <c>fileExtension</c>, <c>workspacePath</c>, and message text <c>content</c> in the <c>attachments</c> list, and consume the execution progress and results through the SSE event stream. If the number of attachments in a single message exceeds the limit, HTTP <c>429</c> <c>QuotaExceeded.AttachmentCount</c> is returned.</description></item>
        /// </ol>
        /// <pre><code class="language-python">from pathlib import Path
        /// import requests
        /// def send_file_to_session(openapi_client, session_id: str, local_file_path: str, prompt: str) -&gt; None:
        ///     path = Path(local_file_path)
        ///     source_name = path.name                        # Example: &quot;report.md&quot;
        ///     file_ext = path.suffix.lstrip(&quot;.&quot;).lower()     # Example: &quot;md&quot; (lowercase, without a leading dot)
        ///     # 1. Create a session attachment upload task (POST /openapi/v1/agent/sessions/{sessionId}/attachments/upload-tasks)
        ///     create_resp = openapi_client.create_attachments_upload_task(
        ///         session_id=session_id,
        ///         body={
        ///             &quot;sourceName&quot;: source_name,
        ///             &quot;fileExtension&quot;: file_ext,
        ///         },
        ///     )
        ///     upload_task = create_resp[&quot;data&quot;]
        ///     file_id = upload_task[&quot;fileId&quot;]
        ///     workspace_path = upload_task[&quot;workspacePath&quot;]
        ///     # 2. Upload the file directly to OSS via multipart/form-data before expiresAt (no OpenAPI signature headers required)
        ///     # Note: All fields in formFields must be submitted as-is and placed before the file field (the default data + files order in requests satisfies this)
        ///     with path.open(&quot;rb&quot;) as file_obj:
        ///         oss_resp = requests.post(
        ///             upload_task[&quot;uploadUrl&quot;],
        ///             data=upload_task[&quot;formFields&quot;],
        ///             files={&quot;file&quot;: (source_name, file_obj, &quot;application/octet-stream&quot;)},
        ///             timeout=60,
        ///         )
        ///     if oss_resp.status_code not in (200, 204):
        ///         raise RuntimeError(f&quot;OSS form upload failed: HTTP {oss_resp.status_code}, {oss_resp.text}&quot;)
        ///     # 3. Confirm attachment upload completion and write to the session workspace (PUT /openapi/v1/agent/sessions/{sessionId}/attachments/upload-tasks/{fileId}/finish)
        ///     openapi_client.finish_attachments_upload_task(
        ///         session_id=session_id,
        ///         file_id=file_id,
        ///         body={
        ///             &quot;sourceName&quot;: source_name,
        ///             &quot;fileExtension&quot;: file_ext,
        ///             &quot;workspacePath&quot;: workspace_path,
        ///         },
        ///     )
        ///     # 4. Send a message with attachments and consume the SSE event stream (POST /openapi/v1/agent/sessions/{sessionId}/messages)
        ///     sse_events = openapi_client.send_message(
        ///         session_id=session_id,
        ///         body={
        ///             &quot;type&quot;: &quot;MESSAGE&quot;,
        ///             &quot;content&quot;: prompt,
        ///             &quot;attachments&quot;: [
        ///                 {
        ///                     &quot;fileId&quot;: file_id,
        ///                     &quot;sourceName&quot;: source_name,
        ///                     &quot;fileExtension&quot;: file_ext,
        ///                     &quot;workspacePath&quot;: workspace_path,
        ///                 }
        ///             ],
        ///         },
        ///     )
        ///     for event in sse_events:
        ///         if event[&quot;type&quot;] in (&quot;TEXT_MESSAGE_CONTENT&quot;, &quot;TEXT_MESSAGE_CHUNK&quot;):
        ///             print(event.get(&quot;delta&quot;, &quot;&quot;), end=&quot;&quot;, flush=True)
        ///         elif event[&quot;type&quot;] == &quot;RUN_ERROR&quot;:
        ///             raise RuntimeError(f&quot;Run error: {event.get(\\&quot;code\\&quot;)} - {event.get(\\&quot;message\\&quot;)}&quot;)
        ///         elif event[&quot;type&quot;] == &quot;RUN_FINISHED&quot;:
        ///             # outcome.type being &quot;success&quot; indicates completion; if it is &quot;interrupt&quot;, continue replying according to the interrupt protocol
        ///             break
        /// </c></pre>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateAttachmentsUploadTaskRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateAttachmentsUploadTaskResponse
        /// </returns>
        public async Task<CreateAttachmentsUploadTaskResponse> CreateAttachmentsUploadTaskWithOptionsAsync(string sessionId, CreateAttachmentsUploadTaskRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FileExtension))
            {
                body["fileExtension"] = request.FileExtension;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SourceName))
            {
                body["sourceName"] = request.SourceName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateAttachmentsUploadTask",
                Version = "2026-08-01",
                Protocol = "HTTPS",
                Pathname = "/openapi/v1/agent/sessions/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sessionId) + "/attachments/upload-tasks",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateAttachmentsUploadTaskResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an attachment upload task for a session.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Creates an upload task for a single attachment in a specified session and returns the OSS direct form-based upload URL and signature parameters. To send a file to a session in a single request, you must sequentially perform OSS direct form-based upload, call FinishAttachmentsUploadTask, and then call SendMessage.</para>
        /// <h3>Attachment upload limits</h3>
        /// <para>The default configurations for session attachment uploads are as follows (the actual limits enforced by the server prevail):</para>
        /// <list type="bullet">
        /// <item><description><b>Supported image formats (lowercase file name extensions without a leading dot)</b>: <c>jpg</c>, <c>jpeg</c>, <c>png</c>, <c>bmp</c>, and <c>webp</c>.</description></item>
        /// <item><description><b>Supported document and compressed archive formats (lowercase file name extensions without a leading dot)</b>:<list type="bullet">
        /// <item><description>Text documents: <c>md</c>, <c>markdown</c>, <c>pdf</c>, <c>doc</c>, <c>docx</c>, <c>dot</c>, <c>dotx</c>, <c>docm</c>, <c>dotm</c>, <c>rtf</c>, and <c>odt</c>.</description></item>
        /// <item><description>Spreadsheets: <c>xls</c>, <c>xlsx</c>, <c>xlsm</c>, <c>csv</c>, and <c>tsv</c>.</description></item>
        /// <item><description>Presentations: <c>ppt</c>, <c>pptx</c>, <c>potx</c>, <c>pptm</c>, <c>potm</c>, and <c>ppsm</c>.</description></item>
        /// <item><description>Compressed archives: <c>zip</c>, <c>tar</c>, <c>gz</c>, <c>tgz</c>, <c>bz2</c>, and <c>xz</c>.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description><b>Maximum size of a single file</b>: <c>100 MB</c> (<c>104,857,600</c> bytes).</description></item>
        /// <item><description><b>Maximum number of attachments per session message</b>: A single message can contain up to <b>5 images</b> and <b>3 documents or compressed archive files</b>.</description></item>
        /// </list>
        /// <h3>Orchestration flow for session file upload and sending</h3>
        /// <para>To send a local file to a session and trigger processing, follow these four steps in order (perform Steps 1 to 3 for each file to be sent; if you want to send multiple files in a single message, you can include them all in the <c>attachments</c> array in Step 4 after all uploads are confirmed):</para>
        /// <ol>
        /// <item><description><b>Create an upload task (<c>CreateAttachmentsUploadTask</c>)</b>: Pass the <c>sessionId</c>, the original file name <c>sourceName</c>, and the lowercase file extension without a leading dot <c>fileExtension</c> to obtain the <c>fileId</c>, <c>workspacePath</c>, <c>uploadUrl</c>, <c>formFields</c>, and <c>expiresAt</c>. If the file extension is not allowed, the API directly returns HTTP <c>400</c> (<c>InvalidParameter.FileExtensionNotAllowed</c>).</description></item>
        /// <item><description><b>Upload the file directly to OSS (<c>HTTP POST uploadUrl</c>)</b>: Before <c>expiresAt</c> expires, send a <c>multipart/form-data</c> form upload request to <c>uploadUrl</c>. You must submit all signature key-value pairs in <c>formFields</c> as form fields exactly as they are, and place them before the binary file field <c>file</c>. This request is sent directly to OSS and does not carry Alibaba Cloud OpenAPI signature headers. A successful upload returns HTTP <c>200</c> or <c>204</c>. If the maximum size of a single file is exceeded, OSS returns HTTP <c>400</c>.</description></item>
        /// <item><description><b>Confirm upload completion (<c>FinishAttachmentsUploadTask</c>)</b>: Pass the <c>sessionId</c>, <c>fileId</c>, and the <c>sourceName</c>, <c>fileExtension</c>, and <c>workspacePath</c> that are consistent with those in Step 1 to confirm that the file has been written to the session workspace. You cannot reference the attachment in a message before completing this step.</description></item>
        /// <item><description><b>Send a message with attachments (<c>SendMessage</c>)</b>: Pass the <c>fileId</c>, <c>sourceName</c>, <c>fileExtension</c>, <c>workspacePath</c>, and message text <c>content</c> in the <c>attachments</c> list, and consume the execution progress and results through the SSE event stream. If the number of attachments in a single message exceeds the limit, HTTP <c>429</c> <c>QuotaExceeded.AttachmentCount</c> is returned.</description></item>
        /// </ol>
        /// <pre><code class="language-python">from pathlib import Path
        /// import requests
        /// def send_file_to_session(openapi_client, session_id: str, local_file_path: str, prompt: str) -&gt; None:
        ///     path = Path(local_file_path)
        ///     source_name = path.name                        # Example: &quot;report.md&quot;
        ///     file_ext = path.suffix.lstrip(&quot;.&quot;).lower()     # Example: &quot;md&quot; (lowercase, without a leading dot)
        ///     # 1. Create a session attachment upload task (POST /openapi/v1/agent/sessions/{sessionId}/attachments/upload-tasks)
        ///     create_resp = openapi_client.create_attachments_upload_task(
        ///         session_id=session_id,
        ///         body={
        ///             &quot;sourceName&quot;: source_name,
        ///             &quot;fileExtension&quot;: file_ext,
        ///         },
        ///     )
        ///     upload_task = create_resp[&quot;data&quot;]
        ///     file_id = upload_task[&quot;fileId&quot;]
        ///     workspace_path = upload_task[&quot;workspacePath&quot;]
        ///     # 2. Upload the file directly to OSS via multipart/form-data before expiresAt (no OpenAPI signature headers required)
        ///     # Note: All fields in formFields must be submitted as-is and placed before the file field (the default data + files order in requests satisfies this)
        ///     with path.open(&quot;rb&quot;) as file_obj:
        ///         oss_resp = requests.post(
        ///             upload_task[&quot;uploadUrl&quot;],
        ///             data=upload_task[&quot;formFields&quot;],
        ///             files={&quot;file&quot;: (source_name, file_obj, &quot;application/octet-stream&quot;)},
        ///             timeout=60,
        ///         )
        ///     if oss_resp.status_code not in (200, 204):
        ///         raise RuntimeError(f&quot;OSS form upload failed: HTTP {oss_resp.status_code}, {oss_resp.text}&quot;)
        ///     # 3. Confirm attachment upload completion and write to the session workspace (PUT /openapi/v1/agent/sessions/{sessionId}/attachments/upload-tasks/{fileId}/finish)
        ///     openapi_client.finish_attachments_upload_task(
        ///         session_id=session_id,
        ///         file_id=file_id,
        ///         body={
        ///             &quot;sourceName&quot;: source_name,
        ///             &quot;fileExtension&quot;: file_ext,
        ///             &quot;workspacePath&quot;: workspace_path,
        ///         },
        ///     )
        ///     # 4. Send a message with attachments and consume the SSE event stream (POST /openapi/v1/agent/sessions/{sessionId}/messages)
        ///     sse_events = openapi_client.send_message(
        ///         session_id=session_id,
        ///         body={
        ///             &quot;type&quot;: &quot;MESSAGE&quot;,
        ///             &quot;content&quot;: prompt,
        ///             &quot;attachments&quot;: [
        ///                 {
        ///                     &quot;fileId&quot;: file_id,
        ///                     &quot;sourceName&quot;: source_name,
        ///                     &quot;fileExtension&quot;: file_ext,
        ///                     &quot;workspacePath&quot;: workspace_path,
        ///                 }
        ///             ],
        ///         },
        ///     )
        ///     for event in sse_events:
        ///         if event[&quot;type&quot;] in (&quot;TEXT_MESSAGE_CONTENT&quot;, &quot;TEXT_MESSAGE_CHUNK&quot;):
        ///             print(event.get(&quot;delta&quot;, &quot;&quot;), end=&quot;&quot;, flush=True)
        ///         elif event[&quot;type&quot;] == &quot;RUN_ERROR&quot;:
        ///             raise RuntimeError(f&quot;Run error: {event.get(\\&quot;code\\&quot;)} - {event.get(\\&quot;message\\&quot;)}&quot;)
        ///         elif event[&quot;type&quot;] == &quot;RUN_FINISHED&quot;:
        ///             # outcome.type being &quot;success&quot; indicates completion; if it is &quot;interrupt&quot;, continue replying according to the interrupt protocol
        ///             break
        /// </c></pre>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateAttachmentsUploadTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateAttachmentsUploadTaskResponse
        /// </returns>
        public CreateAttachmentsUploadTaskResponse CreateAttachmentsUploadTask(string sessionId, CreateAttachmentsUploadTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return CreateAttachmentsUploadTaskWithOptions(sessionId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an attachment upload task for a session.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Creates an upload task for a single attachment in a specified session and returns the OSS direct form-based upload URL and signature parameters. To send a file to a session in a single request, you must sequentially perform OSS direct form-based upload, call FinishAttachmentsUploadTask, and then call SendMessage.</para>
        /// <h3>Attachment upload limits</h3>
        /// <para>The default configurations for session attachment uploads are as follows (the actual limits enforced by the server prevail):</para>
        /// <list type="bullet">
        /// <item><description><b>Supported image formats (lowercase file name extensions without a leading dot)</b>: <c>jpg</c>, <c>jpeg</c>, <c>png</c>, <c>bmp</c>, and <c>webp</c>.</description></item>
        /// <item><description><b>Supported document and compressed archive formats (lowercase file name extensions without a leading dot)</b>:<list type="bullet">
        /// <item><description>Text documents: <c>md</c>, <c>markdown</c>, <c>pdf</c>, <c>doc</c>, <c>docx</c>, <c>dot</c>, <c>dotx</c>, <c>docm</c>, <c>dotm</c>, <c>rtf</c>, and <c>odt</c>.</description></item>
        /// <item><description>Spreadsheets: <c>xls</c>, <c>xlsx</c>, <c>xlsm</c>, <c>csv</c>, and <c>tsv</c>.</description></item>
        /// <item><description>Presentations: <c>ppt</c>, <c>pptx</c>, <c>potx</c>, <c>pptm</c>, <c>potm</c>, and <c>ppsm</c>.</description></item>
        /// <item><description>Compressed archives: <c>zip</c>, <c>tar</c>, <c>gz</c>, <c>tgz</c>, <c>bz2</c>, and <c>xz</c>.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description><b>Maximum size of a single file</b>: <c>100 MB</c> (<c>104,857,600</c> bytes).</description></item>
        /// <item><description><b>Maximum number of attachments per session message</b>: A single message can contain up to <b>5 images</b> and <b>3 documents or compressed archive files</b>.</description></item>
        /// </list>
        /// <h3>Orchestration flow for session file upload and sending</h3>
        /// <para>To send a local file to a session and trigger processing, follow these four steps in order (perform Steps 1 to 3 for each file to be sent; if you want to send multiple files in a single message, you can include them all in the <c>attachments</c> array in Step 4 after all uploads are confirmed):</para>
        /// <ol>
        /// <item><description><b>Create an upload task (<c>CreateAttachmentsUploadTask</c>)</b>: Pass the <c>sessionId</c>, the original file name <c>sourceName</c>, and the lowercase file extension without a leading dot <c>fileExtension</c> to obtain the <c>fileId</c>, <c>workspacePath</c>, <c>uploadUrl</c>, <c>formFields</c>, and <c>expiresAt</c>. If the file extension is not allowed, the API directly returns HTTP <c>400</c> (<c>InvalidParameter.FileExtensionNotAllowed</c>).</description></item>
        /// <item><description><b>Upload the file directly to OSS (<c>HTTP POST uploadUrl</c>)</b>: Before <c>expiresAt</c> expires, send a <c>multipart/form-data</c> form upload request to <c>uploadUrl</c>. You must submit all signature key-value pairs in <c>formFields</c> as form fields exactly as they are, and place them before the binary file field <c>file</c>. This request is sent directly to OSS and does not carry Alibaba Cloud OpenAPI signature headers. A successful upload returns HTTP <c>200</c> or <c>204</c>. If the maximum size of a single file is exceeded, OSS returns HTTP <c>400</c>.</description></item>
        /// <item><description><b>Confirm upload completion (<c>FinishAttachmentsUploadTask</c>)</b>: Pass the <c>sessionId</c>, <c>fileId</c>, and the <c>sourceName</c>, <c>fileExtension</c>, and <c>workspacePath</c> that are consistent with those in Step 1 to confirm that the file has been written to the session workspace. You cannot reference the attachment in a message before completing this step.</description></item>
        /// <item><description><b>Send a message with attachments (<c>SendMessage</c>)</b>: Pass the <c>fileId</c>, <c>sourceName</c>, <c>fileExtension</c>, <c>workspacePath</c>, and message text <c>content</c> in the <c>attachments</c> list, and consume the execution progress and results through the SSE event stream. If the number of attachments in a single message exceeds the limit, HTTP <c>429</c> <c>QuotaExceeded.AttachmentCount</c> is returned.</description></item>
        /// </ol>
        /// <pre><code class="language-python">from pathlib import Path
        /// import requests
        /// def send_file_to_session(openapi_client, session_id: str, local_file_path: str, prompt: str) -&gt; None:
        ///     path = Path(local_file_path)
        ///     source_name = path.name                        # Example: &quot;report.md&quot;
        ///     file_ext = path.suffix.lstrip(&quot;.&quot;).lower()     # Example: &quot;md&quot; (lowercase, without a leading dot)
        ///     # 1. Create a session attachment upload task (POST /openapi/v1/agent/sessions/{sessionId}/attachments/upload-tasks)
        ///     create_resp = openapi_client.create_attachments_upload_task(
        ///         session_id=session_id,
        ///         body={
        ///             &quot;sourceName&quot;: source_name,
        ///             &quot;fileExtension&quot;: file_ext,
        ///         },
        ///     )
        ///     upload_task = create_resp[&quot;data&quot;]
        ///     file_id = upload_task[&quot;fileId&quot;]
        ///     workspace_path = upload_task[&quot;workspacePath&quot;]
        ///     # 2. Upload the file directly to OSS via multipart/form-data before expiresAt (no OpenAPI signature headers required)
        ///     # Note: All fields in formFields must be submitted as-is and placed before the file field (the default data + files order in requests satisfies this)
        ///     with path.open(&quot;rb&quot;) as file_obj:
        ///         oss_resp = requests.post(
        ///             upload_task[&quot;uploadUrl&quot;],
        ///             data=upload_task[&quot;formFields&quot;],
        ///             files={&quot;file&quot;: (source_name, file_obj, &quot;application/octet-stream&quot;)},
        ///             timeout=60,
        ///         )
        ///     if oss_resp.status_code not in (200, 204):
        ///         raise RuntimeError(f&quot;OSS form upload failed: HTTP {oss_resp.status_code}, {oss_resp.text}&quot;)
        ///     # 3. Confirm attachment upload completion and write to the session workspace (PUT /openapi/v1/agent/sessions/{sessionId}/attachments/upload-tasks/{fileId}/finish)
        ///     openapi_client.finish_attachments_upload_task(
        ///         session_id=session_id,
        ///         file_id=file_id,
        ///         body={
        ///             &quot;sourceName&quot;: source_name,
        ///             &quot;fileExtension&quot;: file_ext,
        ///             &quot;workspacePath&quot;: workspace_path,
        ///         },
        ///     )
        ///     # 4. Send a message with attachments and consume the SSE event stream (POST /openapi/v1/agent/sessions/{sessionId}/messages)
        ///     sse_events = openapi_client.send_message(
        ///         session_id=session_id,
        ///         body={
        ///             &quot;type&quot;: &quot;MESSAGE&quot;,
        ///             &quot;content&quot;: prompt,
        ///             &quot;attachments&quot;: [
        ///                 {
        ///                     &quot;fileId&quot;: file_id,
        ///                     &quot;sourceName&quot;: source_name,
        ///                     &quot;fileExtension&quot;: file_ext,
        ///                     &quot;workspacePath&quot;: workspace_path,
        ///                 }
        ///             ],
        ///         },
        ///     )
        ///     for event in sse_events:
        ///         if event[&quot;type&quot;] in (&quot;TEXT_MESSAGE_CONTENT&quot;, &quot;TEXT_MESSAGE_CHUNK&quot;):
        ///             print(event.get(&quot;delta&quot;, &quot;&quot;), end=&quot;&quot;, flush=True)
        ///         elif event[&quot;type&quot;] == &quot;RUN_ERROR&quot;:
        ///             raise RuntimeError(f&quot;Run error: {event.get(\\&quot;code\\&quot;)} - {event.get(\\&quot;message\\&quot;)}&quot;)
        ///         elif event[&quot;type&quot;] == &quot;RUN_FINISHED&quot;:
        ///             # outcome.type being &quot;success&quot; indicates completion; if it is &quot;interrupt&quot;, continue replying according to the interrupt protocol
        ///             break
        /// </c></pre>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateAttachmentsUploadTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateAttachmentsUploadTaskResponse
        /// </returns>
        public async Task<CreateAttachmentsUploadTaskResponse> CreateAttachmentsUploadTaskAsync(string sessionId, CreateAttachmentsUploadTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await CreateAttachmentsUploadTaskWithOptionsAsync(sessionId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a session.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Creates a session and returns the session information. Use the returned sessionId for subsequent operations such as sending messages, querying records, and updating the session.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateSessionRequest
        /// </param>
        /// <param name="headers">
        /// CreateSessionHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateSessionResponse
        /// </returns>
        public CreateSessionResponse CreateSessionWithOptions(CreateSessionRequest request, CreateSessionHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Title))
            {
                body["title"] = request.Title;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.XOpenAgentIdempotencyKey))
            {
                realHeaders["X-OpenAgent-Idempotency-Key"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.XOpenAgentIdempotencyKey);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateSession",
                Version = "2026-08-01",
                Protocol = "HTTPS",
                Pathname = "/openapi/v1/agent/sessions",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateSessionResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a session.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Creates a session and returns the session information. Use the returned sessionId for subsequent operations such as sending messages, querying records, and updating the session.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateSessionRequest
        /// </param>
        /// <param name="headers">
        /// CreateSessionHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateSessionResponse
        /// </returns>
        public async Task<CreateSessionResponse> CreateSessionWithOptionsAsync(CreateSessionRequest request, CreateSessionHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Title))
            {
                body["title"] = request.Title;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.XOpenAgentIdempotencyKey))
            {
                realHeaders["X-OpenAgent-Idempotency-Key"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.XOpenAgentIdempotencyKey);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateSession",
                Version = "2026-08-01",
                Protocol = "HTTPS",
                Pathname = "/openapi/v1/agent/sessions",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateSessionResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a session.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Creates a session and returns the session information. Use the returned sessionId for subsequent operations such as sending messages, querying records, and updating the session.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateSessionRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateSessionResponse
        /// </returns>
        public CreateSessionResponse CreateSession(CreateSessionRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            CreateSessionHeaders headers = new CreateSessionHeaders();
            return CreateSessionWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a session.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Creates a session and returns the session information. Use the returned sessionId for subsequent operations such as sending messages, querying records, and updating the session.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateSessionRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateSessionResponse
        /// </returns>
        public async Task<CreateSessionResponse> CreateSessionAsync(CreateSessionRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            CreateSessionHeaders headers = new CreateSessionHeaders();
            return await CreateSessionWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a session.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deletes a specified session. Returns a 404 Session.NotFound error if the session does not exist or has been deleted.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteSessionRequest
        /// </param>
        /// <param name="headers">
        /// DeleteSessionHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteSessionResponse
        /// </returns>
        public DeleteSessionResponse DeleteSessionWithOptions(string sessionId, DeleteSessionRequest request, DeleteSessionHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.XOpenAgentIdempotencyKey))
            {
                realHeaders["X-OpenAgent-Idempotency-Key"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.XOpenAgentIdempotencyKey);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteSession",
                Version = "2026-08-01",
                Protocol = "HTTPS",
                Pathname = "/openapi/v1/agent/sessions/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sessionId),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteSessionResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a session.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deletes a specified session. Returns a 404 Session.NotFound error if the session does not exist or has been deleted.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteSessionRequest
        /// </param>
        /// <param name="headers">
        /// DeleteSessionHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteSessionResponse
        /// </returns>
        public async Task<DeleteSessionResponse> DeleteSessionWithOptionsAsync(string sessionId, DeleteSessionRequest request, DeleteSessionHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.XOpenAgentIdempotencyKey))
            {
                realHeaders["X-OpenAgent-Idempotency-Key"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.XOpenAgentIdempotencyKey);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteSession",
                Version = "2026-08-01",
                Protocol = "HTTPS",
                Pathname = "/openapi/v1/agent/sessions/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sessionId),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteSessionResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a session.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deletes a specified session. Returns a 404 Session.NotFound error if the session does not exist or has been deleted.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteSessionRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteSessionResponse
        /// </returns>
        public DeleteSessionResponse DeleteSession(string sessionId, DeleteSessionRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            DeleteSessionHeaders headers = new DeleteSessionHeaders();
            return DeleteSessionWithOptions(sessionId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a session.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deletes a specified session. Returns a 404 Session.NotFound error if the session does not exist or has been deleted.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteSessionRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteSessionResponse
        /// </returns>
        public async Task<DeleteSessionResponse> DeleteSessionAsync(string sessionId, DeleteSessionRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            DeleteSessionHeaders headers = new DeleteSessionHeaders();
            return await DeleteSessionWithOptionsAsync(sessionId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Completes a session attachment upload task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Confirms that a single attachment for a specified session has been uploaded to Object Storage Service (OSS) and written to the session workspace. To send a file to a session, you must complete CreateAttachmentsUploadTask, OSS form-based direct upload, and SendMessage in sequence.</para>
        /// <h3>Attachment upload limits</h3>
        /// <para>The default configurations for session attachment uploads are as follows. The actual limits are subject to the effective server-side configuration.</para>
        /// <list type="bullet">
        /// <item><description><b>Supported image formats (lowercase extensions without a leading dot)</b>: <c>jpg</c>, <c>jpeg</c>, <c>png</c>, <c>bmp</c>, and <c>webp</c>.</description></item>
        /// <item><description><b>Supported document and compressed archive formats (lowercase extensions without a leading dot)</b>:<list type="bullet">
        /// <item><description>Text documents: <c>md</c>, <c>markdown</c>, <c>pdf</c>, <c>doc</c>, <c>docx</c>, <c>dot</c>, <c>dotx</c>, <c>docm</c>, <c>dotm</c>, <c>rtf</c>, and <c>odt</c>.</description></item>
        /// <item><description>Spreadsheet data: <c>xls</c>, <c>xlsx</c>, <c>xlsm</c>, <c>csv</c>, and <c>tsv</c>.</description></item>
        /// <item><description>Presentations: <c>ppt</c>, <c>pptx</c>, <c>potx</c>, <c>pptm</c>, <c>potm</c>, and <c>ppsm</c>.</description></item>
        /// <item><description>Compressed archives: <c>zip</c>, <c>tar</c>, <c>gz</c>, <c>tgz</c>, <c>bz2</c>, and <c>xz</c>.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description><b>Maximum size of a single file</b>: <c>100 MB</c> (<c>104,857,600</c> bytes).</description></item>
        /// <item><description><b>Maximum number of attachments per session message</b>: A single message can contain up to <b>5 images</b> and <b>3 documents or compressed archive files</b>.</description></item>
        /// </list>
        /// <h3>Orchestration flow for session file upload and sending</h3>
        /// <para>To send a local file to a session and trigger processing, follow these four steps in order. Perform Steps 1 to 3 for each file to be sent. If you want to send multiple files in a single message, you can include all confirmed files in the <c>attachments</c> array in Step 4.</para>
        /// <ol>
        /// <item><description><b>Create an upload task (<c>CreateAttachmentsUploadTask</c>)</b>: Pass the <c>sessionId</c>, the original file name <c>sourceName</c>, and the lowercase file extension without a leading dot <c>fileExtension</c> to obtain the <c>fileId</c>, <c>workspacePath</c>, <c>uploadUrl</c>, <c>formFields</c>, and <c>expiresAt</c>. If the file extension is not allowed, the API operation directly returns HTTP <c>400</c> (<c>InvalidParameter.FileExtensionNotAllowed</c>).</description></item>
        /// <item><description><b>Upload the file directly to OSS (<c>HTTP POST uploadUrl</c>)</b>: Before <c>expiresAt</c> expires, send a <c>multipart/form-data</c> form upload request to <c>uploadUrl</c>. You must submit all signature key-value pairs in <c>formFields</c> as form fields exactly as they are, and place them before the binary file field <c>file</c>. This request is sent directly to OSS and does not carry Alibaba Cloud OpenAPI signature headers. A successful upload returns HTTP <c>200</c> or <c>204</c>. If the maximum size of a single file is exceeded, OSS returns HTTP <c>400</c>.</description></item>
        /// <item><description><b>Confirm upload completion (<c>FinishAttachmentsUploadTask</c>)</b>: Pass the <c>sessionId</c>, <c>fileId</c>, and the <c>sourceName</c>, <c>fileExtension</c>, and <c>workspacePath</c> that are consistent with those in Step 1 to confirm that the file has been written to the session workspace. You cannot reference the attachment in a message before completing this step.</description></item>
        /// <item><description><b>Send a message with attachments (<c>SendMessage</c>)</b>: Pass the <c>fileId</c>, <c>sourceName</c>, <c>fileExtension</c>, <c>workspacePath</c>, and message text <c>content</c> in the <c>attachments</c> list, and consume the execution progress and results through the Server-Sent Events (SSE) event stream. If the number of attachments in a single message exceeds the limit, HTTP <c>429</c> <c>QuotaExceeded.AttachmentCount</c> is returned.</description></item>
        /// </ol>
        /// <pre><code class="language-python">from pathlib import Path
        /// import requests
        /// def send_file_to_session(openapi_client, session_id: str, local_file_path: str, prompt: str) -&gt; None:
        ///     path = Path(local_file_path)
        ///     source_name = path.name                        # Example: &quot;report.md&quot;
        ///     file_ext = path.suffix.lstrip(&quot;.&quot;).lower()     # Example: &quot;md&quot; (lowercase, without a leading dot)
        ///     # 1. Create a session attachment upload task (POST /openapi/v1/agent/sessions/{sessionId}/attachments/upload-tasks)
        ///     create_resp = openapi_client.create_attachments_upload_task(
        ///         session_id=session_id,
        ///         body={
        ///             &quot;sourceName&quot;: source_name,
        ///             &quot;fileExtension&quot;: file_ext,
        ///         },
        ///     )
        ///     upload_task = create_resp[&quot;data&quot;]
        ///     file_id = upload_task[&quot;fileId&quot;]
        ///     workspace_path = upload_task[&quot;workspacePath&quot;]
        ///     # 2. Upload the file directly to OSS via multipart/form-data before expiresAt (no OpenAPI signature headers required)
        ///     # Note: All fields in formFields must be submitted exactly as they are and placed before the file field (the default data + files order in requests meets this requirement)
        ///     with path.open(&quot;rb&quot;) as file_obj:
        ///         oss_resp = requests.post(
        ///             upload_task[&quot;uploadUrl&quot;],
        ///             data=upload_task[&quot;formFields&quot;],
        ///             files={&quot;file&quot;: (source_name, file_obj, &quot;application/octet-stream&quot;)},
        ///             timeout=60,
        ///         )
        ///     if oss_resp.status_code not in (200, 204):
        ///         raise RuntimeError(f&quot;OSS form upload failed: HTTP {oss_resp.status_code}, {oss_resp.text}&quot;)
        ///     # 3. Confirm that the attachment upload is complete and written to the session workspace (PUT /openapi/v1/agent/sessions/{sessionId}/attachments/upload-tasks/{fileId}/finish)
        ///     openapi_client.finish_attachments_upload_task(
        ///         session_id=session_id,
        ///         file_id=file_id,
        ///         body={
        ///             &quot;sourceName&quot;: source_name,
        ///             &quot;fileExtension&quot;: file_ext,
        ///             &quot;workspacePath&quot;: workspace_path,
        ///         },
        ///     )
        ///     # 4. Send a message with attachments and consume the SSE event stream (POST /openapi/v1/agent/sessions/{sessionId}/messages)
        ///     sse_events = openapi_client.send_message(
        ///         session_id=session_id,
        ///         body={
        ///             &quot;type&quot;: &quot;MESSAGE&quot;,
        ///             &quot;content&quot;: prompt,
        ///             &quot;attachments&quot;: [
        ///                 {
        ///                     &quot;fileId&quot;: file_id,
        ///                     &quot;sourceName&quot;: source_name,
        ///                     &quot;fileExtension&quot;: file_ext,
        ///                     &quot;workspacePath&quot;: workspace_path,
        ///                 }
        ///             ],
        ///         },
        ///     )
        ///     for event in sse_events:
        ///         if event[&quot;type&quot;] in (&quot;TEXT_MESSAGE_CONTENT&quot;, &quot;TEXT_MESSAGE_CHUNK&quot;):
        ///             print(event.get(&quot;delta&quot;, &quot;&quot;), end=&quot;&quot;, flush=True)
        ///         elif event[&quot;type&quot;] == &quot;RUN_ERROR&quot;:
        ///             raise RuntimeError(f&quot;Execution error: {event.get(\\&quot;code\\&quot;)} - {event.get(\\&quot;message\\&quot;)}&quot;)
        ///         elif event[&quot;type&quot;] == &quot;RUN_FINISHED&quot;:
        ///             # If outcome.type is &quot;success&quot;, the execution is complete. If it is &quot;interrupt&quot;, continue replying according to the interrupt protocol.
        ///             break
        /// </c></pre>
        /// </description>
        /// 
        /// <param name="request">
        /// FinishAttachmentsUploadTaskRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// FinishAttachmentsUploadTaskResponse
        /// </returns>
        public FinishAttachmentsUploadTaskResponse FinishAttachmentsUploadTaskWithOptions(string sessionId, string fileId, FinishAttachmentsUploadTaskRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FileExtension))
            {
                body["fileExtension"] = request.FileExtension;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SourceName))
            {
                body["sourceName"] = request.SourceName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspacePath))
            {
                body["workspacePath"] = request.WorkspacePath;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "FinishAttachmentsUploadTask",
                Version = "2026-08-01",
                Protocol = "HTTPS",
                Pathname = "/openapi/v1/agent/sessions/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sessionId) + "/attachments/upload-tasks/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(fileId) + "/finish",
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<FinishAttachmentsUploadTaskResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Completes a session attachment upload task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Confirms that a single attachment for a specified session has been uploaded to Object Storage Service (OSS) and written to the session workspace. To send a file to a session, you must complete CreateAttachmentsUploadTask, OSS form-based direct upload, and SendMessage in sequence.</para>
        /// <h3>Attachment upload limits</h3>
        /// <para>The default configurations for session attachment uploads are as follows. The actual limits are subject to the effective server-side configuration.</para>
        /// <list type="bullet">
        /// <item><description><b>Supported image formats (lowercase extensions without a leading dot)</b>: <c>jpg</c>, <c>jpeg</c>, <c>png</c>, <c>bmp</c>, and <c>webp</c>.</description></item>
        /// <item><description><b>Supported document and compressed archive formats (lowercase extensions without a leading dot)</b>:<list type="bullet">
        /// <item><description>Text documents: <c>md</c>, <c>markdown</c>, <c>pdf</c>, <c>doc</c>, <c>docx</c>, <c>dot</c>, <c>dotx</c>, <c>docm</c>, <c>dotm</c>, <c>rtf</c>, and <c>odt</c>.</description></item>
        /// <item><description>Spreadsheet data: <c>xls</c>, <c>xlsx</c>, <c>xlsm</c>, <c>csv</c>, and <c>tsv</c>.</description></item>
        /// <item><description>Presentations: <c>ppt</c>, <c>pptx</c>, <c>potx</c>, <c>pptm</c>, <c>potm</c>, and <c>ppsm</c>.</description></item>
        /// <item><description>Compressed archives: <c>zip</c>, <c>tar</c>, <c>gz</c>, <c>tgz</c>, <c>bz2</c>, and <c>xz</c>.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description><b>Maximum size of a single file</b>: <c>100 MB</c> (<c>104,857,600</c> bytes).</description></item>
        /// <item><description><b>Maximum number of attachments per session message</b>: A single message can contain up to <b>5 images</b> and <b>3 documents or compressed archive files</b>.</description></item>
        /// </list>
        /// <h3>Orchestration flow for session file upload and sending</h3>
        /// <para>To send a local file to a session and trigger processing, follow these four steps in order. Perform Steps 1 to 3 for each file to be sent. If you want to send multiple files in a single message, you can include all confirmed files in the <c>attachments</c> array in Step 4.</para>
        /// <ol>
        /// <item><description><b>Create an upload task (<c>CreateAttachmentsUploadTask</c>)</b>: Pass the <c>sessionId</c>, the original file name <c>sourceName</c>, and the lowercase file extension without a leading dot <c>fileExtension</c> to obtain the <c>fileId</c>, <c>workspacePath</c>, <c>uploadUrl</c>, <c>formFields</c>, and <c>expiresAt</c>. If the file extension is not allowed, the API operation directly returns HTTP <c>400</c> (<c>InvalidParameter.FileExtensionNotAllowed</c>).</description></item>
        /// <item><description><b>Upload the file directly to OSS (<c>HTTP POST uploadUrl</c>)</b>: Before <c>expiresAt</c> expires, send a <c>multipart/form-data</c> form upload request to <c>uploadUrl</c>. You must submit all signature key-value pairs in <c>formFields</c> as form fields exactly as they are, and place them before the binary file field <c>file</c>. This request is sent directly to OSS and does not carry Alibaba Cloud OpenAPI signature headers. A successful upload returns HTTP <c>200</c> or <c>204</c>. If the maximum size of a single file is exceeded, OSS returns HTTP <c>400</c>.</description></item>
        /// <item><description><b>Confirm upload completion (<c>FinishAttachmentsUploadTask</c>)</b>: Pass the <c>sessionId</c>, <c>fileId</c>, and the <c>sourceName</c>, <c>fileExtension</c>, and <c>workspacePath</c> that are consistent with those in Step 1 to confirm that the file has been written to the session workspace. You cannot reference the attachment in a message before completing this step.</description></item>
        /// <item><description><b>Send a message with attachments (<c>SendMessage</c>)</b>: Pass the <c>fileId</c>, <c>sourceName</c>, <c>fileExtension</c>, <c>workspacePath</c>, and message text <c>content</c> in the <c>attachments</c> list, and consume the execution progress and results through the Server-Sent Events (SSE) event stream. If the number of attachments in a single message exceeds the limit, HTTP <c>429</c> <c>QuotaExceeded.AttachmentCount</c> is returned.</description></item>
        /// </ol>
        /// <pre><code class="language-python">from pathlib import Path
        /// import requests
        /// def send_file_to_session(openapi_client, session_id: str, local_file_path: str, prompt: str) -&gt; None:
        ///     path = Path(local_file_path)
        ///     source_name = path.name                        # Example: &quot;report.md&quot;
        ///     file_ext = path.suffix.lstrip(&quot;.&quot;).lower()     # Example: &quot;md&quot; (lowercase, without a leading dot)
        ///     # 1. Create a session attachment upload task (POST /openapi/v1/agent/sessions/{sessionId}/attachments/upload-tasks)
        ///     create_resp = openapi_client.create_attachments_upload_task(
        ///         session_id=session_id,
        ///         body={
        ///             &quot;sourceName&quot;: source_name,
        ///             &quot;fileExtension&quot;: file_ext,
        ///         },
        ///     )
        ///     upload_task = create_resp[&quot;data&quot;]
        ///     file_id = upload_task[&quot;fileId&quot;]
        ///     workspace_path = upload_task[&quot;workspacePath&quot;]
        ///     # 2. Upload the file directly to OSS via multipart/form-data before expiresAt (no OpenAPI signature headers required)
        ///     # Note: All fields in formFields must be submitted exactly as they are and placed before the file field (the default data + files order in requests meets this requirement)
        ///     with path.open(&quot;rb&quot;) as file_obj:
        ///         oss_resp = requests.post(
        ///             upload_task[&quot;uploadUrl&quot;],
        ///             data=upload_task[&quot;formFields&quot;],
        ///             files={&quot;file&quot;: (source_name, file_obj, &quot;application/octet-stream&quot;)},
        ///             timeout=60,
        ///         )
        ///     if oss_resp.status_code not in (200, 204):
        ///         raise RuntimeError(f&quot;OSS form upload failed: HTTP {oss_resp.status_code}, {oss_resp.text}&quot;)
        ///     # 3. Confirm that the attachment upload is complete and written to the session workspace (PUT /openapi/v1/agent/sessions/{sessionId}/attachments/upload-tasks/{fileId}/finish)
        ///     openapi_client.finish_attachments_upload_task(
        ///         session_id=session_id,
        ///         file_id=file_id,
        ///         body={
        ///             &quot;sourceName&quot;: source_name,
        ///             &quot;fileExtension&quot;: file_ext,
        ///             &quot;workspacePath&quot;: workspace_path,
        ///         },
        ///     )
        ///     # 4. Send a message with attachments and consume the SSE event stream (POST /openapi/v1/agent/sessions/{sessionId}/messages)
        ///     sse_events = openapi_client.send_message(
        ///         session_id=session_id,
        ///         body={
        ///             &quot;type&quot;: &quot;MESSAGE&quot;,
        ///             &quot;content&quot;: prompt,
        ///             &quot;attachments&quot;: [
        ///                 {
        ///                     &quot;fileId&quot;: file_id,
        ///                     &quot;sourceName&quot;: source_name,
        ///                     &quot;fileExtension&quot;: file_ext,
        ///                     &quot;workspacePath&quot;: workspace_path,
        ///                 }
        ///             ],
        ///         },
        ///     )
        ///     for event in sse_events:
        ///         if event[&quot;type&quot;] in (&quot;TEXT_MESSAGE_CONTENT&quot;, &quot;TEXT_MESSAGE_CHUNK&quot;):
        ///             print(event.get(&quot;delta&quot;, &quot;&quot;), end=&quot;&quot;, flush=True)
        ///         elif event[&quot;type&quot;] == &quot;RUN_ERROR&quot;:
        ///             raise RuntimeError(f&quot;Execution error: {event.get(\\&quot;code\\&quot;)} - {event.get(\\&quot;message\\&quot;)}&quot;)
        ///         elif event[&quot;type&quot;] == &quot;RUN_FINISHED&quot;:
        ///             # If outcome.type is &quot;success&quot;, the execution is complete. If it is &quot;interrupt&quot;, continue replying according to the interrupt protocol.
        ///             break
        /// </c></pre>
        /// </description>
        /// 
        /// <param name="request">
        /// FinishAttachmentsUploadTaskRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// FinishAttachmentsUploadTaskResponse
        /// </returns>
        public async Task<FinishAttachmentsUploadTaskResponse> FinishAttachmentsUploadTaskWithOptionsAsync(string sessionId, string fileId, FinishAttachmentsUploadTaskRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FileExtension))
            {
                body["fileExtension"] = request.FileExtension;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SourceName))
            {
                body["sourceName"] = request.SourceName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspacePath))
            {
                body["workspacePath"] = request.WorkspacePath;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "FinishAttachmentsUploadTask",
                Version = "2026-08-01",
                Protocol = "HTTPS",
                Pathname = "/openapi/v1/agent/sessions/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sessionId) + "/attachments/upload-tasks/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(fileId) + "/finish",
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<FinishAttachmentsUploadTaskResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Completes a session attachment upload task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Confirms that a single attachment for a specified session has been uploaded to Object Storage Service (OSS) and written to the session workspace. To send a file to a session, you must complete CreateAttachmentsUploadTask, OSS form-based direct upload, and SendMessage in sequence.</para>
        /// <h3>Attachment upload limits</h3>
        /// <para>The default configurations for session attachment uploads are as follows. The actual limits are subject to the effective server-side configuration.</para>
        /// <list type="bullet">
        /// <item><description><b>Supported image formats (lowercase extensions without a leading dot)</b>: <c>jpg</c>, <c>jpeg</c>, <c>png</c>, <c>bmp</c>, and <c>webp</c>.</description></item>
        /// <item><description><b>Supported document and compressed archive formats (lowercase extensions without a leading dot)</b>:<list type="bullet">
        /// <item><description>Text documents: <c>md</c>, <c>markdown</c>, <c>pdf</c>, <c>doc</c>, <c>docx</c>, <c>dot</c>, <c>dotx</c>, <c>docm</c>, <c>dotm</c>, <c>rtf</c>, and <c>odt</c>.</description></item>
        /// <item><description>Spreadsheet data: <c>xls</c>, <c>xlsx</c>, <c>xlsm</c>, <c>csv</c>, and <c>tsv</c>.</description></item>
        /// <item><description>Presentations: <c>ppt</c>, <c>pptx</c>, <c>potx</c>, <c>pptm</c>, <c>potm</c>, and <c>ppsm</c>.</description></item>
        /// <item><description>Compressed archives: <c>zip</c>, <c>tar</c>, <c>gz</c>, <c>tgz</c>, <c>bz2</c>, and <c>xz</c>.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description><b>Maximum size of a single file</b>: <c>100 MB</c> (<c>104,857,600</c> bytes).</description></item>
        /// <item><description><b>Maximum number of attachments per session message</b>: A single message can contain up to <b>5 images</b> and <b>3 documents or compressed archive files</b>.</description></item>
        /// </list>
        /// <h3>Orchestration flow for session file upload and sending</h3>
        /// <para>To send a local file to a session and trigger processing, follow these four steps in order. Perform Steps 1 to 3 for each file to be sent. If you want to send multiple files in a single message, you can include all confirmed files in the <c>attachments</c> array in Step 4.</para>
        /// <ol>
        /// <item><description><b>Create an upload task (<c>CreateAttachmentsUploadTask</c>)</b>: Pass the <c>sessionId</c>, the original file name <c>sourceName</c>, and the lowercase file extension without a leading dot <c>fileExtension</c> to obtain the <c>fileId</c>, <c>workspacePath</c>, <c>uploadUrl</c>, <c>formFields</c>, and <c>expiresAt</c>. If the file extension is not allowed, the API operation directly returns HTTP <c>400</c> (<c>InvalidParameter.FileExtensionNotAllowed</c>).</description></item>
        /// <item><description><b>Upload the file directly to OSS (<c>HTTP POST uploadUrl</c>)</b>: Before <c>expiresAt</c> expires, send a <c>multipart/form-data</c> form upload request to <c>uploadUrl</c>. You must submit all signature key-value pairs in <c>formFields</c> as form fields exactly as they are, and place them before the binary file field <c>file</c>. This request is sent directly to OSS and does not carry Alibaba Cloud OpenAPI signature headers. A successful upload returns HTTP <c>200</c> or <c>204</c>. If the maximum size of a single file is exceeded, OSS returns HTTP <c>400</c>.</description></item>
        /// <item><description><b>Confirm upload completion (<c>FinishAttachmentsUploadTask</c>)</b>: Pass the <c>sessionId</c>, <c>fileId</c>, and the <c>sourceName</c>, <c>fileExtension</c>, and <c>workspacePath</c> that are consistent with those in Step 1 to confirm that the file has been written to the session workspace. You cannot reference the attachment in a message before completing this step.</description></item>
        /// <item><description><b>Send a message with attachments (<c>SendMessage</c>)</b>: Pass the <c>fileId</c>, <c>sourceName</c>, <c>fileExtension</c>, <c>workspacePath</c>, and message text <c>content</c> in the <c>attachments</c> list, and consume the execution progress and results through the Server-Sent Events (SSE) event stream. If the number of attachments in a single message exceeds the limit, HTTP <c>429</c> <c>QuotaExceeded.AttachmentCount</c> is returned.</description></item>
        /// </ol>
        /// <pre><code class="language-python">from pathlib import Path
        /// import requests
        /// def send_file_to_session(openapi_client, session_id: str, local_file_path: str, prompt: str) -&gt; None:
        ///     path = Path(local_file_path)
        ///     source_name = path.name                        # Example: &quot;report.md&quot;
        ///     file_ext = path.suffix.lstrip(&quot;.&quot;).lower()     # Example: &quot;md&quot; (lowercase, without a leading dot)
        ///     # 1. Create a session attachment upload task (POST /openapi/v1/agent/sessions/{sessionId}/attachments/upload-tasks)
        ///     create_resp = openapi_client.create_attachments_upload_task(
        ///         session_id=session_id,
        ///         body={
        ///             &quot;sourceName&quot;: source_name,
        ///             &quot;fileExtension&quot;: file_ext,
        ///         },
        ///     )
        ///     upload_task = create_resp[&quot;data&quot;]
        ///     file_id = upload_task[&quot;fileId&quot;]
        ///     workspace_path = upload_task[&quot;workspacePath&quot;]
        ///     # 2. Upload the file directly to OSS via multipart/form-data before expiresAt (no OpenAPI signature headers required)
        ///     # Note: All fields in formFields must be submitted exactly as they are and placed before the file field (the default data + files order in requests meets this requirement)
        ///     with path.open(&quot;rb&quot;) as file_obj:
        ///         oss_resp = requests.post(
        ///             upload_task[&quot;uploadUrl&quot;],
        ///             data=upload_task[&quot;formFields&quot;],
        ///             files={&quot;file&quot;: (source_name, file_obj, &quot;application/octet-stream&quot;)},
        ///             timeout=60,
        ///         )
        ///     if oss_resp.status_code not in (200, 204):
        ///         raise RuntimeError(f&quot;OSS form upload failed: HTTP {oss_resp.status_code}, {oss_resp.text}&quot;)
        ///     # 3. Confirm that the attachment upload is complete and written to the session workspace (PUT /openapi/v1/agent/sessions/{sessionId}/attachments/upload-tasks/{fileId}/finish)
        ///     openapi_client.finish_attachments_upload_task(
        ///         session_id=session_id,
        ///         file_id=file_id,
        ///         body={
        ///             &quot;sourceName&quot;: source_name,
        ///             &quot;fileExtension&quot;: file_ext,
        ///             &quot;workspacePath&quot;: workspace_path,
        ///         },
        ///     )
        ///     # 4. Send a message with attachments and consume the SSE event stream (POST /openapi/v1/agent/sessions/{sessionId}/messages)
        ///     sse_events = openapi_client.send_message(
        ///         session_id=session_id,
        ///         body={
        ///             &quot;type&quot;: &quot;MESSAGE&quot;,
        ///             &quot;content&quot;: prompt,
        ///             &quot;attachments&quot;: [
        ///                 {
        ///                     &quot;fileId&quot;: file_id,
        ///                     &quot;sourceName&quot;: source_name,
        ///                     &quot;fileExtension&quot;: file_ext,
        ///                     &quot;workspacePath&quot;: workspace_path,
        ///                 }
        ///             ],
        ///         },
        ///     )
        ///     for event in sse_events:
        ///         if event[&quot;type&quot;] in (&quot;TEXT_MESSAGE_CONTENT&quot;, &quot;TEXT_MESSAGE_CHUNK&quot;):
        ///             print(event.get(&quot;delta&quot;, &quot;&quot;), end=&quot;&quot;, flush=True)
        ///         elif event[&quot;type&quot;] == &quot;RUN_ERROR&quot;:
        ///             raise RuntimeError(f&quot;Execution error: {event.get(\\&quot;code\\&quot;)} - {event.get(\\&quot;message\\&quot;)}&quot;)
        ///         elif event[&quot;type&quot;] == &quot;RUN_FINISHED&quot;:
        ///             # If outcome.type is &quot;success&quot;, the execution is complete. If it is &quot;interrupt&quot;, continue replying according to the interrupt protocol.
        ///             break
        /// </c></pre>
        /// </description>
        /// 
        /// <param name="request">
        /// FinishAttachmentsUploadTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// FinishAttachmentsUploadTaskResponse
        /// </returns>
        public FinishAttachmentsUploadTaskResponse FinishAttachmentsUploadTask(string sessionId, string fileId, FinishAttachmentsUploadTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return FinishAttachmentsUploadTaskWithOptions(sessionId, fileId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Completes a session attachment upload task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Confirms that a single attachment for a specified session has been uploaded to Object Storage Service (OSS) and written to the session workspace. To send a file to a session, you must complete CreateAttachmentsUploadTask, OSS form-based direct upload, and SendMessage in sequence.</para>
        /// <h3>Attachment upload limits</h3>
        /// <para>The default configurations for session attachment uploads are as follows. The actual limits are subject to the effective server-side configuration.</para>
        /// <list type="bullet">
        /// <item><description><b>Supported image formats (lowercase extensions without a leading dot)</b>: <c>jpg</c>, <c>jpeg</c>, <c>png</c>, <c>bmp</c>, and <c>webp</c>.</description></item>
        /// <item><description><b>Supported document and compressed archive formats (lowercase extensions without a leading dot)</b>:<list type="bullet">
        /// <item><description>Text documents: <c>md</c>, <c>markdown</c>, <c>pdf</c>, <c>doc</c>, <c>docx</c>, <c>dot</c>, <c>dotx</c>, <c>docm</c>, <c>dotm</c>, <c>rtf</c>, and <c>odt</c>.</description></item>
        /// <item><description>Spreadsheet data: <c>xls</c>, <c>xlsx</c>, <c>xlsm</c>, <c>csv</c>, and <c>tsv</c>.</description></item>
        /// <item><description>Presentations: <c>ppt</c>, <c>pptx</c>, <c>potx</c>, <c>pptm</c>, <c>potm</c>, and <c>ppsm</c>.</description></item>
        /// <item><description>Compressed archives: <c>zip</c>, <c>tar</c>, <c>gz</c>, <c>tgz</c>, <c>bz2</c>, and <c>xz</c>.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description><b>Maximum size of a single file</b>: <c>100 MB</c> (<c>104,857,600</c> bytes).</description></item>
        /// <item><description><b>Maximum number of attachments per session message</b>: A single message can contain up to <b>5 images</b> and <b>3 documents or compressed archive files</b>.</description></item>
        /// </list>
        /// <h3>Orchestration flow for session file upload and sending</h3>
        /// <para>To send a local file to a session and trigger processing, follow these four steps in order. Perform Steps 1 to 3 for each file to be sent. If you want to send multiple files in a single message, you can include all confirmed files in the <c>attachments</c> array in Step 4.</para>
        /// <ol>
        /// <item><description><b>Create an upload task (<c>CreateAttachmentsUploadTask</c>)</b>: Pass the <c>sessionId</c>, the original file name <c>sourceName</c>, and the lowercase file extension without a leading dot <c>fileExtension</c> to obtain the <c>fileId</c>, <c>workspacePath</c>, <c>uploadUrl</c>, <c>formFields</c>, and <c>expiresAt</c>. If the file extension is not allowed, the API operation directly returns HTTP <c>400</c> (<c>InvalidParameter.FileExtensionNotAllowed</c>).</description></item>
        /// <item><description><b>Upload the file directly to OSS (<c>HTTP POST uploadUrl</c>)</b>: Before <c>expiresAt</c> expires, send a <c>multipart/form-data</c> form upload request to <c>uploadUrl</c>. You must submit all signature key-value pairs in <c>formFields</c> as form fields exactly as they are, and place them before the binary file field <c>file</c>. This request is sent directly to OSS and does not carry Alibaba Cloud OpenAPI signature headers. A successful upload returns HTTP <c>200</c> or <c>204</c>. If the maximum size of a single file is exceeded, OSS returns HTTP <c>400</c>.</description></item>
        /// <item><description><b>Confirm upload completion (<c>FinishAttachmentsUploadTask</c>)</b>: Pass the <c>sessionId</c>, <c>fileId</c>, and the <c>sourceName</c>, <c>fileExtension</c>, and <c>workspacePath</c> that are consistent with those in Step 1 to confirm that the file has been written to the session workspace. You cannot reference the attachment in a message before completing this step.</description></item>
        /// <item><description><b>Send a message with attachments (<c>SendMessage</c>)</b>: Pass the <c>fileId</c>, <c>sourceName</c>, <c>fileExtension</c>, <c>workspacePath</c>, and message text <c>content</c> in the <c>attachments</c> list, and consume the execution progress and results through the Server-Sent Events (SSE) event stream. If the number of attachments in a single message exceeds the limit, HTTP <c>429</c> <c>QuotaExceeded.AttachmentCount</c> is returned.</description></item>
        /// </ol>
        /// <pre><code class="language-python">from pathlib import Path
        /// import requests
        /// def send_file_to_session(openapi_client, session_id: str, local_file_path: str, prompt: str) -&gt; None:
        ///     path = Path(local_file_path)
        ///     source_name = path.name                        # Example: &quot;report.md&quot;
        ///     file_ext = path.suffix.lstrip(&quot;.&quot;).lower()     # Example: &quot;md&quot; (lowercase, without a leading dot)
        ///     # 1. Create a session attachment upload task (POST /openapi/v1/agent/sessions/{sessionId}/attachments/upload-tasks)
        ///     create_resp = openapi_client.create_attachments_upload_task(
        ///         session_id=session_id,
        ///         body={
        ///             &quot;sourceName&quot;: source_name,
        ///             &quot;fileExtension&quot;: file_ext,
        ///         },
        ///     )
        ///     upload_task = create_resp[&quot;data&quot;]
        ///     file_id = upload_task[&quot;fileId&quot;]
        ///     workspace_path = upload_task[&quot;workspacePath&quot;]
        ///     # 2. Upload the file directly to OSS via multipart/form-data before expiresAt (no OpenAPI signature headers required)
        ///     # Note: All fields in formFields must be submitted exactly as they are and placed before the file field (the default data + files order in requests meets this requirement)
        ///     with path.open(&quot;rb&quot;) as file_obj:
        ///         oss_resp = requests.post(
        ///             upload_task[&quot;uploadUrl&quot;],
        ///             data=upload_task[&quot;formFields&quot;],
        ///             files={&quot;file&quot;: (source_name, file_obj, &quot;application/octet-stream&quot;)},
        ///             timeout=60,
        ///         )
        ///     if oss_resp.status_code not in (200, 204):
        ///         raise RuntimeError(f&quot;OSS form upload failed: HTTP {oss_resp.status_code}, {oss_resp.text}&quot;)
        ///     # 3. Confirm that the attachment upload is complete and written to the session workspace (PUT /openapi/v1/agent/sessions/{sessionId}/attachments/upload-tasks/{fileId}/finish)
        ///     openapi_client.finish_attachments_upload_task(
        ///         session_id=session_id,
        ///         file_id=file_id,
        ///         body={
        ///             &quot;sourceName&quot;: source_name,
        ///             &quot;fileExtension&quot;: file_ext,
        ///             &quot;workspacePath&quot;: workspace_path,
        ///         },
        ///     )
        ///     # 4. Send a message with attachments and consume the SSE event stream (POST /openapi/v1/agent/sessions/{sessionId}/messages)
        ///     sse_events = openapi_client.send_message(
        ///         session_id=session_id,
        ///         body={
        ///             &quot;type&quot;: &quot;MESSAGE&quot;,
        ///             &quot;content&quot;: prompt,
        ///             &quot;attachments&quot;: [
        ///                 {
        ///                     &quot;fileId&quot;: file_id,
        ///                     &quot;sourceName&quot;: source_name,
        ///                     &quot;fileExtension&quot;: file_ext,
        ///                     &quot;workspacePath&quot;: workspace_path,
        ///                 }
        ///             ],
        ///         },
        ///     )
        ///     for event in sse_events:
        ///         if event[&quot;type&quot;] in (&quot;TEXT_MESSAGE_CONTENT&quot;, &quot;TEXT_MESSAGE_CHUNK&quot;):
        ///             print(event.get(&quot;delta&quot;, &quot;&quot;), end=&quot;&quot;, flush=True)
        ///         elif event[&quot;type&quot;] == &quot;RUN_ERROR&quot;:
        ///             raise RuntimeError(f&quot;Execution error: {event.get(\\&quot;code\\&quot;)} - {event.get(\\&quot;message\\&quot;)}&quot;)
        ///         elif event[&quot;type&quot;] == &quot;RUN_FINISHED&quot;:
        ///             # If outcome.type is &quot;success&quot;, the execution is complete. If it is &quot;interrupt&quot;, continue replying according to the interrupt protocol.
        ///             break
        /// </c></pre>
        /// </description>
        /// 
        /// <param name="request">
        /// FinishAttachmentsUploadTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// FinishAttachmentsUploadTaskResponse
        /// </returns>
        public async Task<FinishAttachmentsUploadTaskResponse> FinishAttachmentsUploadTaskAsync(string sessionId, string fileId, FinishAttachmentsUploadTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await FinishAttachmentsUploadTaskWithOptionsAsync(sessionId, fileId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the download link for a scheduled job artifact.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves a temporary HTTPS download link for a specified scheduled job artifact. You can first query scheduled jobs and their artifact information by calling ListAuthorizedJobSchedules and ListJobScheduleArtifacts, and then call this operation to obtain the temporary download link. The link is valid until the time specified by expiresAt.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetJobWorkspaceFileUrlRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetJobWorkspaceFileUrlResponse
        /// </returns>
        public GetJobWorkspaceFileUrlResponse GetJobWorkspaceFileUrlWithOptions(string jobScheduleId, string jobExecutionId, GetJobWorkspaceFileUrlRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Path))
            {
                query["path"] = request.Path;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetJobWorkspaceFileUrl",
                Version = "2026-08-01",
                Protocol = "HTTPS",
                Pathname = "/openapi/v1/job-schedules/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(jobScheduleId) + "/executions/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(jobExecutionId) + "/workspace/files/download-url",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetJobWorkspaceFileUrlResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the download link for a scheduled job artifact.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves a temporary HTTPS download link for a specified scheduled job artifact. You can first query scheduled jobs and their artifact information by calling ListAuthorizedJobSchedules and ListJobScheduleArtifacts, and then call this operation to obtain the temporary download link. The link is valid until the time specified by expiresAt.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetJobWorkspaceFileUrlRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetJobWorkspaceFileUrlResponse
        /// </returns>
        public async Task<GetJobWorkspaceFileUrlResponse> GetJobWorkspaceFileUrlWithOptionsAsync(string jobScheduleId, string jobExecutionId, GetJobWorkspaceFileUrlRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Path))
            {
                query["path"] = request.Path;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetJobWorkspaceFileUrl",
                Version = "2026-08-01",
                Protocol = "HTTPS",
                Pathname = "/openapi/v1/job-schedules/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(jobScheduleId) + "/executions/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(jobExecutionId) + "/workspace/files/download-url",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetJobWorkspaceFileUrlResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the download link for a scheduled job artifact.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves a temporary HTTPS download link for a specified scheduled job artifact. You can first query scheduled jobs and their artifact information by calling ListAuthorizedJobSchedules and ListJobScheduleArtifacts, and then call this operation to obtain the temporary download link. The link is valid until the time specified by expiresAt.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetJobWorkspaceFileUrlRequest
        /// </param>
        /// 
        /// <returns>
        /// GetJobWorkspaceFileUrlResponse
        /// </returns>
        public GetJobWorkspaceFileUrlResponse GetJobWorkspaceFileUrl(string jobScheduleId, string jobExecutionId, GetJobWorkspaceFileUrlRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetJobWorkspaceFileUrlWithOptions(jobScheduleId, jobExecutionId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the download link for a scheduled job artifact.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves a temporary HTTPS download link for a specified scheduled job artifact. You can first query scheduled jobs and their artifact information by calling ListAuthorizedJobSchedules and ListJobScheduleArtifacts, and then call this operation to obtain the temporary download link. The link is valid until the time specified by expiresAt.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetJobWorkspaceFileUrlRequest
        /// </param>
        /// 
        /// <returns>
        /// GetJobWorkspaceFileUrlResponse
        /// </returns>
        public async Task<GetJobWorkspaceFileUrlResponse> GetJobWorkspaceFileUrlAsync(string jobScheduleId, string jobExecutionId, GetJobWorkspaceFileUrlRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetJobWorkspaceFileUrlWithOptionsAsync(jobScheduleId, jobExecutionId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the read-only mode.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the read-only mode switch for the current account. The switch is enabled by default if not configured.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetReadonlyModeRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetReadonlyModeResponse
        /// </returns>
        public GetReadonlyModeResponse GetReadonlyModeWithOptions(GetReadonlyModeRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetReadonlyMode",
                Version = "2026-08-01",
                Protocol = "HTTPS",
                Pathname = "/openapi/v1/user/configs/readonly",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetReadonlyModeResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the read-only mode.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the read-only mode switch for the current account. The switch is enabled by default if not configured.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetReadonlyModeRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetReadonlyModeResponse
        /// </returns>
        public async Task<GetReadonlyModeResponse> GetReadonlyModeWithOptionsAsync(GetReadonlyModeRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetReadonlyMode",
                Version = "2026-08-01",
                Protocol = "HTTPS",
                Pathname = "/openapi/v1/user/configs/readonly",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetReadonlyModeResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the read-only mode.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the read-only mode switch for the current account. The switch is enabled by default if not configured.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetReadonlyModeRequest
        /// </param>
        /// 
        /// <returns>
        /// GetReadonlyModeResponse
        /// </returns>
        public GetReadonlyModeResponse GetReadonlyMode(GetReadonlyModeRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetReadonlyModeWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the read-only mode.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the read-only mode switch for the current account. The switch is enabled by default if not configured.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetReadonlyModeRequest
        /// </param>
        /// 
        /// <returns>
        /// GetReadonlyModeResponse
        /// </returns>
        public async Task<GetReadonlyModeResponse> GetReadonlyModeAsync(GetReadonlyModeRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetReadonlyModeWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a run.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the status and interrupt information of a specified run.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetRunRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetRunResponse
        /// </returns>
        public GetRunResponse GetRunWithOptions(string sessionId, string runId, GetRunRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetRun",
                Version = "2026-08-01",
                Protocol = "HTTPS",
                Pathname = "/openapi/v1/agent/sessions/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sessionId) + "/runs/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(runId),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetRunResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a run.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the status and interrupt information of a specified run.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetRunRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetRunResponse
        /// </returns>
        public async Task<GetRunResponse> GetRunWithOptionsAsync(string sessionId, string runId, GetRunRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetRun",
                Version = "2026-08-01",
                Protocol = "HTTPS",
                Pathname = "/openapi/v1/agent/sessions/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sessionId) + "/runs/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(runId),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetRunResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a run.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the status and interrupt information of a specified run.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetRunRequest
        /// </param>
        /// 
        /// <returns>
        /// GetRunResponse
        /// </returns>
        public GetRunResponse GetRun(string sessionId, string runId, GetRunRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetRunWithOptions(sessionId, runId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a run.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the status and interrupt information of a specified run.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetRunRequest
        /// </param>
        /// 
        /// <returns>
        /// GetRunResponse
        /// </returns>
        public async Task<GetRunResponse> GetRunAsync(string sessionId, string runId, GetRunRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetRunWithOptionsAsync(sessionId, runId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a session.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the title, status, pinning information, and the ID and status of the most recent run of a specified session.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetSessionRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetSessionResponse
        /// </returns>
        public GetSessionResponse GetSessionWithOptions(string sessionId, GetSessionRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetSession",
                Version = "2026-08-01",
                Protocol = "HTTPS",
                Pathname = "/openapi/v1/agent/sessions/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sessionId),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetSessionResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a session.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the title, status, pinning information, and the ID and status of the most recent run of a specified session.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetSessionRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetSessionResponse
        /// </returns>
        public async Task<GetSessionResponse> GetSessionWithOptionsAsync(string sessionId, GetSessionRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetSession",
                Version = "2026-08-01",
                Protocol = "HTTPS",
                Pathname = "/openapi/v1/agent/sessions/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sessionId),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetSessionResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a session.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the title, status, pinning information, and the ID and status of the most recent run of a specified session.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetSessionRequest
        /// </param>
        /// 
        /// <returns>
        /// GetSessionResponse
        /// </returns>
        public GetSessionResponse GetSession(string sessionId, GetSessionRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetSessionWithOptions(sessionId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a session.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the title, status, pinning information, and the ID and status of the most recent run of a specified session.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetSessionRequest
        /// </param>
        /// 
        /// <returns>
        /// GetSessionResponse
        /// </returns>
        public async Task<GetSessionResponse> GetSessionAsync(string sessionId, GetSessionRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetSessionWithOptionsAsync(sessionId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the download link for a session workspace file.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves a temporary HTTPS download link for a specified session workspace file. The path is obtained from the file paths returned by ListWorkspaceFiles, and the link is valid until the time specified by expiresAt.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetWorkspaceFileUrlRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetWorkspaceFileUrlResponse
        /// </returns>
        public GetWorkspaceFileUrlResponse GetWorkspaceFileUrlWithOptions(string sessionId, GetWorkspaceFileUrlRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Path))
            {
                query["path"] = request.Path;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetWorkspaceFileUrl",
                Version = "2026-08-01",
                Protocol = "HTTPS",
                Pathname = "/openapi/v1/agent/sessions/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sessionId) + "/workspace/files/download-url",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetWorkspaceFileUrlResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the download link for a session workspace file.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves a temporary HTTPS download link for a specified session workspace file. The path is obtained from the file paths returned by ListWorkspaceFiles, and the link is valid until the time specified by expiresAt.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetWorkspaceFileUrlRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetWorkspaceFileUrlResponse
        /// </returns>
        public async Task<GetWorkspaceFileUrlResponse> GetWorkspaceFileUrlWithOptionsAsync(string sessionId, GetWorkspaceFileUrlRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Path))
            {
                query["path"] = request.Path;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetWorkspaceFileUrl",
                Version = "2026-08-01",
                Protocol = "HTTPS",
                Pathname = "/openapi/v1/agent/sessions/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sessionId) + "/workspace/files/download-url",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetWorkspaceFileUrlResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the download link for a session workspace file.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves a temporary HTTPS download link for a specified session workspace file. The path is obtained from the file paths returned by ListWorkspaceFiles, and the link is valid until the time specified by expiresAt.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetWorkspaceFileUrlRequest
        /// </param>
        /// 
        /// <returns>
        /// GetWorkspaceFileUrlResponse
        /// </returns>
        public GetWorkspaceFileUrlResponse GetWorkspaceFileUrl(string sessionId, GetWorkspaceFileUrlRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetWorkspaceFileUrlWithOptions(sessionId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the download link for a session workspace file.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves a temporary HTTPS download link for a specified session workspace file. The path is obtained from the file paths returned by ListWorkspaceFiles, and the link is valid until the time specified by expiresAt.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetWorkspaceFileUrlRequest
        /// </param>
        /// 
        /// <returns>
        /// GetWorkspaceFileUrlResponse
        /// </returns>
        public async Task<GetWorkspaceFileUrlResponse> GetWorkspaceFileUrlAsync(string sessionId, GetWorkspaceFileUrlRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetWorkspaceFileUrlWithOptionsAsync(sessionId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists session artifacts.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Performs a paging query on the list of artifact files generated in regular sessions associated with the current identity. Supports filtering by file type and file name substring. Results are sorted in descending order by file modification time. After obtaining the sessionId and path of a returned entry, you can call GetWorkspaceFileUrl to obtain a temporary download URL.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListArtifactsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListArtifactsResponse
        /// </returns>
        public ListArtifactsResponse ListArtifactsWithOptions(ListArtifactsRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FileTypes))
            {
                query["fileTypes"] = request.FileTypes;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Keyword))
            {
                query["keyword"] = request.Keyword;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["maxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["nextToken"] = request.NextToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListArtifacts",
                Version = "2026-08-01",
                Protocol = "HTTPS",
                Pathname = "/openapi/v1/artifacts",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListArtifactsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists session artifacts.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Performs a paging query on the list of artifact files generated in regular sessions associated with the current identity. Supports filtering by file type and file name substring. Results are sorted in descending order by file modification time. After obtaining the sessionId and path of a returned entry, you can call GetWorkspaceFileUrl to obtain a temporary download URL.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListArtifactsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListArtifactsResponse
        /// </returns>
        public async Task<ListArtifactsResponse> ListArtifactsWithOptionsAsync(ListArtifactsRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FileTypes))
            {
                query["fileTypes"] = request.FileTypes;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Keyword))
            {
                query["keyword"] = request.Keyword;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["maxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["nextToken"] = request.NextToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListArtifacts",
                Version = "2026-08-01",
                Protocol = "HTTPS",
                Pathname = "/openapi/v1/artifacts",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListArtifactsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists session artifacts.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Performs a paging query on the list of artifact files generated in regular sessions associated with the current identity. Supports filtering by file type and file name substring. Results are sorted in descending order by file modification time. After obtaining the sessionId and path of a returned entry, you can call GetWorkspaceFileUrl to obtain a temporary download URL.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListArtifactsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListArtifactsResponse
        /// </returns>
        public ListArtifactsResponse ListArtifacts(ListArtifactsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ListArtifactsWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists session artifacts.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Performs a paging query on the list of artifact files generated in regular sessions associated with the current identity. Supports filtering by file type and file name substring. Results are sorted in descending order by file modification time. After obtaining the sessionId and path of a returned entry, you can call GetWorkspaceFileUrl to obtain a temporary download URL.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListArtifactsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListArtifactsResponse
        /// </returns>
        public async Task<ListArtifactsResponse> ListArtifactsAsync(ListArtifactsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ListArtifactsWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists the scheduled tasks with artifact permissions.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Performs a paging query of the scheduled nodes for which the current identity has the artifact viewing permission (openagent:ListJobScheduleArtifacts) and that contain at least one valid artifact record. The list includes both enabled and disabled nodes. After you obtain the jobScheduleId, you can invoke ListJobScheduleArtifacts to query the artifact files of the scheduled node.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListAuthorizedJobSchedulesRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListAuthorizedJobSchedulesResponse
        /// </returns>
        public ListAuthorizedJobSchedulesResponse ListAuthorizedJobSchedulesWithOptions(ListAuthorizedJobSchedulesRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["maxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["nextToken"] = request.NextToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListAuthorizedJobSchedules",
                Version = "2026-08-01",
                Protocol = "HTTPS",
                Pathname = "/openapi/v1/authorized-job-schedules",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListAuthorizedJobSchedulesResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists the scheduled tasks with artifact permissions.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Performs a paging query of the scheduled nodes for which the current identity has the artifact viewing permission (openagent:ListJobScheduleArtifacts) and that contain at least one valid artifact record. The list includes both enabled and disabled nodes. After you obtain the jobScheduleId, you can invoke ListJobScheduleArtifacts to query the artifact files of the scheduled node.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListAuthorizedJobSchedulesRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListAuthorizedJobSchedulesResponse
        /// </returns>
        public async Task<ListAuthorizedJobSchedulesResponse> ListAuthorizedJobSchedulesWithOptionsAsync(ListAuthorizedJobSchedulesRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["maxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["nextToken"] = request.NextToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListAuthorizedJobSchedules",
                Version = "2026-08-01",
                Protocol = "HTTPS",
                Pathname = "/openapi/v1/authorized-job-schedules",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListAuthorizedJobSchedulesResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists the scheduled tasks with artifact permissions.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Performs a paging query of the scheduled nodes for which the current identity has the artifact viewing permission (openagent:ListJobScheduleArtifacts) and that contain at least one valid artifact record. The list includes both enabled and disabled nodes. After you obtain the jobScheduleId, you can invoke ListJobScheduleArtifacts to query the artifact files of the scheduled node.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListAuthorizedJobSchedulesRequest
        /// </param>
        /// 
        /// <returns>
        /// ListAuthorizedJobSchedulesResponse
        /// </returns>
        public ListAuthorizedJobSchedulesResponse ListAuthorizedJobSchedules(ListAuthorizedJobSchedulesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ListAuthorizedJobSchedulesWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists the scheduled tasks with artifact permissions.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Performs a paging query of the scheduled nodes for which the current identity has the artifact viewing permission (openagent:ListJobScheduleArtifacts) and that contain at least one valid artifact record. The list includes both enabled and disabled nodes. After you obtain the jobScheduleId, you can invoke ListJobScheduleArtifacts to query the artifact files of the scheduled node.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListAuthorizedJobSchedulesRequest
        /// </param>
        /// 
        /// <returns>
        /// ListAuthorizedJobSchedulesResponse
        /// </returns>
        public async Task<ListAuthorizedJobSchedulesResponse> ListAuthorizedJobSchedulesAsync(ListAuthorizedJobSchedulesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ListAuthorizedJobSchedulesWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists the artifacts of a scheduled task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Performs a paging query for the list of artifact files generated across all executions of the specified scheduled task. Supports filtering by file category and literal substring of the file name. The results are sorted in descending order by file modification time. You can call ListAuthorizedJobSchedules to obtain a jobScheduleId with artifact viewing permissions, and then pass it to this operation to query the artifact details under the task.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListJobScheduleArtifactsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListJobScheduleArtifactsResponse
        /// </returns>
        public ListJobScheduleArtifactsResponse ListJobScheduleArtifactsWithOptions(string jobScheduleId, ListJobScheduleArtifactsRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FileTypes))
            {
                query["fileTypes"] = request.FileTypes;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Keyword))
            {
                query["keyword"] = request.Keyword;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["maxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["nextToken"] = request.NextToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListJobScheduleArtifacts",
                Version = "2026-08-01",
                Protocol = "HTTPS",
                Pathname = "/openapi/v1/job-schedules/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(jobScheduleId) + "/artifacts",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListJobScheduleArtifactsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists the artifacts of a scheduled task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Performs a paging query for the list of artifact files generated across all executions of the specified scheduled task. Supports filtering by file category and literal substring of the file name. The results are sorted in descending order by file modification time. You can call ListAuthorizedJobSchedules to obtain a jobScheduleId with artifact viewing permissions, and then pass it to this operation to query the artifact details under the task.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListJobScheduleArtifactsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListJobScheduleArtifactsResponse
        /// </returns>
        public async Task<ListJobScheduleArtifactsResponse> ListJobScheduleArtifactsWithOptionsAsync(string jobScheduleId, ListJobScheduleArtifactsRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FileTypes))
            {
                query["fileTypes"] = request.FileTypes;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Keyword))
            {
                query["keyword"] = request.Keyword;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["maxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["nextToken"] = request.NextToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListJobScheduleArtifacts",
                Version = "2026-08-01",
                Protocol = "HTTPS",
                Pathname = "/openapi/v1/job-schedules/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(jobScheduleId) + "/artifacts",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListJobScheduleArtifactsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists the artifacts of a scheduled task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Performs a paging query for the list of artifact files generated across all executions of the specified scheduled task. Supports filtering by file category and literal substring of the file name. The results are sorted in descending order by file modification time. You can call ListAuthorizedJobSchedules to obtain a jobScheduleId with artifact viewing permissions, and then pass it to this operation to query the artifact details under the task.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListJobScheduleArtifactsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListJobScheduleArtifactsResponse
        /// </returns>
        public ListJobScheduleArtifactsResponse ListJobScheduleArtifacts(string jobScheduleId, ListJobScheduleArtifactsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ListJobScheduleArtifactsWithOptions(jobScheduleId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists the artifacts of a scheduled task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Performs a paging query for the list of artifact files generated across all executions of the specified scheduled task. Supports filtering by file category and literal substring of the file name. The results are sorted in descending order by file modification time. You can call ListAuthorizedJobSchedules to obtain a jobScheduleId with artifact viewing permissions, and then pass it to this operation to query the artifact details under the task.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListJobScheduleArtifactsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListJobScheduleArtifactsResponse
        /// </returns>
        public async Task<ListJobScheduleArtifactsResponse> ListJobScheduleArtifactsAsync(string jobScheduleId, ListJobScheduleArtifactsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ListJobScheduleArtifactsWithOptionsAsync(jobScheduleId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists messages.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Performs a paged query on the message timeline of a specified session. Use the returned nextToken for paging to retrieve the next page.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListMessagesRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListMessagesResponse
        /// </returns>
        public ListMessagesResponse ListMessagesWithOptions(string sessionId, ListMessagesRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["maxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["nextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RunId))
            {
                query["runId"] = request.RunId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListMessages",
                Version = "2026-08-01",
                Protocol = "HTTPS",
                Pathname = "/openapi/v1/agent/sessions/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sessionId) + "/messages",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListMessagesResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists messages.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Performs a paged query on the message timeline of a specified session. Use the returned nextToken for paging to retrieve the next page.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListMessagesRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListMessagesResponse
        /// </returns>
        public async Task<ListMessagesResponse> ListMessagesWithOptionsAsync(string sessionId, ListMessagesRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["maxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["nextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RunId))
            {
                query["runId"] = request.RunId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListMessages",
                Version = "2026-08-01",
                Protocol = "HTTPS",
                Pathname = "/openapi/v1/agent/sessions/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sessionId) + "/messages",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListMessagesResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists messages.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Performs a paged query on the message timeline of a specified session. Use the returned nextToken for paging to retrieve the next page.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListMessagesRequest
        /// </param>
        /// 
        /// <returns>
        /// ListMessagesResponse
        /// </returns>
        public ListMessagesResponse ListMessages(string sessionId, ListMessagesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ListMessagesWithOptions(sessionId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists messages.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Performs a paged query on the message timeline of a specified session. Use the returned nextToken for paging to retrieve the next page.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListMessagesRequest
        /// </param>
        /// 
        /// <returns>
        /// ListMessagesResponse
        /// </returns>
        public async Task<ListMessagesResponse> ListMessagesAsync(string sessionId, ListMessagesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ListMessagesWithOptionsAsync(sessionId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists the sessions.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Performs a paged query for the list of sessions accessible to the identity used to invoke the API. Use the returned nextToken to retrieve the next page.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListSessionsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListSessionsResponse
        /// </returns>
        public ListSessionsResponse ListSessionsWithOptions(ListSessionsRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["maxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["nextToken"] = request.NextToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListSessions",
                Version = "2026-08-01",
                Protocol = "HTTPS",
                Pathname = "/openapi/v1/agent/sessions",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListSessionsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists the sessions.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Performs a paged query for the list of sessions accessible to the identity used to invoke the API. Use the returned nextToken to retrieve the next page.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListSessionsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListSessionsResponse
        /// </returns>
        public async Task<ListSessionsResponse> ListSessionsWithOptionsAsync(ListSessionsRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["maxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["nextToken"] = request.NextToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListSessions",
                Version = "2026-08-01",
                Protocol = "HTTPS",
                Pathname = "/openapi/v1/agent/sessions",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListSessionsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists the sessions.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Performs a paged query for the list of sessions accessible to the identity used to invoke the API. Use the returned nextToken to retrieve the next page.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListSessionsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListSessionsResponse
        /// </returns>
        public ListSessionsResponse ListSessions(ListSessionsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ListSessionsWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists the sessions.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Performs a paged query for the list of sessions accessible to the identity used to invoke the API. Use the returned nextToken to retrieve the next page.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListSessionsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListSessionsResponse
        /// </returns>
        public async Task<ListSessionsResponse> ListSessionsAsync(ListSessionsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ListSessionsWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists files in a session workspace.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Lists files in a specified session workspace by using a paged query. Supports paging and filtering by path prefix or file type. After obtaining the file path, you can invoke GetWorkspaceFileUrl to obtain a temporary download URL.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListWorkspaceFilesRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListWorkspaceFilesResponse
        /// </returns>
        public ListWorkspaceFilesResponse ListWorkspaceFilesWithOptions(string sessionId, ListWorkspaceFilesRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["maxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["nextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Prefix))
            {
                query["prefix"] = request.Prefix;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Type))
            {
                query["type"] = request.Type;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListWorkspaceFiles",
                Version = "2026-08-01",
                Protocol = "HTTPS",
                Pathname = "/openapi/v1/agent/sessions/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sessionId) + "/workspace/files",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListWorkspaceFilesResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists files in a session workspace.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Lists files in a specified session workspace by using a paged query. Supports paging and filtering by path prefix or file type. After obtaining the file path, you can invoke GetWorkspaceFileUrl to obtain a temporary download URL.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListWorkspaceFilesRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListWorkspaceFilesResponse
        /// </returns>
        public async Task<ListWorkspaceFilesResponse> ListWorkspaceFilesWithOptionsAsync(string sessionId, ListWorkspaceFilesRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["maxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["nextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Prefix))
            {
                query["prefix"] = request.Prefix;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Type))
            {
                query["type"] = request.Type;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListWorkspaceFiles",
                Version = "2026-08-01",
                Protocol = "HTTPS",
                Pathname = "/openapi/v1/agent/sessions/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sessionId) + "/workspace/files",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListWorkspaceFilesResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists files in a session workspace.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Lists files in a specified session workspace by using a paged query. Supports paging and filtering by path prefix or file type. After obtaining the file path, you can invoke GetWorkspaceFileUrl to obtain a temporary download URL.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListWorkspaceFilesRequest
        /// </param>
        /// 
        /// <returns>
        /// ListWorkspaceFilesResponse
        /// </returns>
        public ListWorkspaceFilesResponse ListWorkspaceFiles(string sessionId, ListWorkspaceFilesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ListWorkspaceFilesWithOptions(sessionId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists files in a session workspace.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Lists files in a specified session workspace by using a paged query. Supports paging and filtering by path prefix or file type. After obtaining the file path, you can invoke GetWorkspaceFileUrl to obtain a temporary download URL.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListWorkspaceFilesRequest
        /// </param>
        /// 
        /// <returns>
        /// ListWorkspaceFilesResponse
        /// </returns>
        public async Task<ListWorkspaceFilesResponse> ListWorkspaceFilesAsync(string sessionId, ListWorkspaceFilesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ListWorkspaceFilesWithOptionsAsync(sessionId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sends a message.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Sends a message to a specified session, submits interrupt handling results, or reconnects to a specified run. Returns the run progress and results through a Server-Sent Events (SSE) stream.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SendMessageRequest
        /// </param>
        /// <param name="headers">
        /// SendMessageHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SendMessageResponse
        /// </returns>
        public SendMessageResponse SendMessageWithOptions(string sessionId, SendMessageRequest request, SendMessageHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Attachments))
            {
                body["attachments"] = request.Attachments;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Commands))
            {
                body["commands"] = request.Commands;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Content))
            {
                body["content"] = request.Content;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ModelId))
            {
                body["modelId"] = request.ModelId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Resume))
            {
                body["resume"] = request.Resume;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RunId))
            {
                body["runId"] = request.RunId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Type))
            {
                body["type"] = request.Type;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.XOpenAgentIdempotencyKey))
            {
                realHeaders["X-OpenAgent-Idempotency-Key"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.XOpenAgentIdempotencyKey);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SendMessage",
                Version = "2026-08-01",
                Protocol = "HTTPS",
                Pathname = "/openapi/v1/agent/sessions/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sessionId) + "/messages",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "string",
            };
            return TeaModel.ToObject<SendMessageResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sends a message.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Sends a message to a specified session, submits interrupt handling results, or reconnects to a specified run. Returns the run progress and results through a Server-Sent Events (SSE) stream.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SendMessageRequest
        /// </param>
        /// <param name="headers">
        /// SendMessageHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SendMessageResponse
        /// </returns>
        public async Task<SendMessageResponse> SendMessageWithOptionsAsync(string sessionId, SendMessageRequest request, SendMessageHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Attachments))
            {
                body["attachments"] = request.Attachments;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Commands))
            {
                body["commands"] = request.Commands;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Content))
            {
                body["content"] = request.Content;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ModelId))
            {
                body["modelId"] = request.ModelId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Resume))
            {
                body["resume"] = request.Resume;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RunId))
            {
                body["runId"] = request.RunId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Type))
            {
                body["type"] = request.Type;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.XOpenAgentIdempotencyKey))
            {
                realHeaders["X-OpenAgent-Idempotency-Key"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.XOpenAgentIdempotencyKey);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SendMessage",
                Version = "2026-08-01",
                Protocol = "HTTPS",
                Pathname = "/openapi/v1/agent/sessions/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sessionId) + "/messages",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "string",
            };
            return TeaModel.ToObject<SendMessageResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sends a message.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Sends a message to a specified session, submits interrupt handling results, or reconnects to a specified run. Returns the run progress and results through a Server-Sent Events (SSE) stream.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SendMessageRequest
        /// </param>
        /// 
        /// <returns>
        /// SendMessageResponse
        /// </returns>
        public SendMessageResponse SendMessage(string sessionId, SendMessageRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            SendMessageHeaders headers = new SendMessageHeaders();
            return SendMessageWithOptions(sessionId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sends a message.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Sends a message to a specified session, submits interrupt handling results, or reconnects to a specified run. Returns the run progress and results through a Server-Sent Events (SSE) stream.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SendMessageRequest
        /// </param>
        /// 
        /// <returns>
        /// SendMessageResponse
        /// </returns>
        public async Task<SendMessageResponse> SendMessageAsync(string sessionId, SendMessageRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            SendMessageHeaders headers = new SendMessageHeaders();
            return await SendMessageWithOptionsAsync(sessionId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the read-only mode.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Enables or disables read-only mode for the current account.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateReadonlyModeRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateReadonlyModeResponse
        /// </returns>
        public UpdateReadonlyModeResponse UpdateReadonlyModeWithOptions(UpdateReadonlyModeRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Value))
            {
                body["value"] = request.Value;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateReadonlyMode",
                Version = "2026-08-01",
                Protocol = "HTTPS",
                Pathname = "/openapi/v1/user/configs/readonly",
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateReadonlyModeResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the read-only mode.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Enables or disables read-only mode for the current account.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateReadonlyModeRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateReadonlyModeResponse
        /// </returns>
        public async Task<UpdateReadonlyModeResponse> UpdateReadonlyModeWithOptionsAsync(UpdateReadonlyModeRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Value))
            {
                body["value"] = request.Value;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateReadonlyMode",
                Version = "2026-08-01",
                Protocol = "HTTPS",
                Pathname = "/openapi/v1/user/configs/readonly",
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateReadonlyModeResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the read-only mode.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Enables or disables read-only mode for the current account.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateReadonlyModeRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateReadonlyModeResponse
        /// </returns>
        public UpdateReadonlyModeResponse UpdateReadonlyMode(UpdateReadonlyModeRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return UpdateReadonlyModeWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the read-only mode.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Enables or disables read-only mode for the current account.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateReadonlyModeRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateReadonlyModeResponse
        /// </returns>
        public async Task<UpdateReadonlyModeResponse> UpdateReadonlyModeAsync(UpdateReadonlyModeRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await UpdateReadonlyModeWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates a session.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Updates the title or pinned status of a specified session. Specify at least one of the title and pinned fields. Fields that are not passed remain unchanged.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateSessionRequest
        /// </param>
        /// <param name="headers">
        /// UpdateSessionHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateSessionResponse
        /// </returns>
        public UpdateSessionResponse UpdateSessionWithOptions(string sessionId, UpdateSessionRequest request, UpdateSessionHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Pinned))
            {
                body["pinned"] = request.Pinned;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Title))
            {
                body["title"] = request.Title;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.XOpenAgentIdempotencyKey))
            {
                realHeaders["X-OpenAgent-Idempotency-Key"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.XOpenAgentIdempotencyKey);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateSession",
                Version = "2026-08-01",
                Protocol = "HTTPS",
                Pathname = "/openapi/v1/agent/sessions/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sessionId),
                Method = "PATCH",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateSessionResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates a session.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Updates the title or pinned status of a specified session. Specify at least one of the title and pinned fields. Fields that are not passed remain unchanged.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateSessionRequest
        /// </param>
        /// <param name="headers">
        /// UpdateSessionHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateSessionResponse
        /// </returns>
        public async Task<UpdateSessionResponse> UpdateSessionWithOptionsAsync(string sessionId, UpdateSessionRequest request, UpdateSessionHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Pinned))
            {
                body["pinned"] = request.Pinned;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Title))
            {
                body["title"] = request.Title;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.XOpenAgentIdempotencyKey))
            {
                realHeaders["X-OpenAgent-Idempotency-Key"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.XOpenAgentIdempotencyKey);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateSession",
                Version = "2026-08-01",
                Protocol = "HTTPS",
                Pathname = "/openapi/v1/agent/sessions/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sessionId),
                Method = "PATCH",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateSessionResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates a session.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Updates the title or pinned status of a specified session. Specify at least one of the title and pinned fields. Fields that are not passed remain unchanged.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateSessionRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateSessionResponse
        /// </returns>
        public UpdateSessionResponse UpdateSession(string sessionId, UpdateSessionRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            UpdateSessionHeaders headers = new UpdateSessionHeaders();
            return UpdateSessionWithOptions(sessionId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates a session.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Updates the title or pinned status of a specified session. Specify at least one of the title and pinned fields. Fields that are not passed remain unchanged.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateSessionRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateSessionResponse
        /// </returns>
        public async Task<UpdateSessionResponse> UpdateSessionAsync(string sessionId, UpdateSessionRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            UpdateSessionHeaders headers = new UpdateSessionHeaders();
            return await UpdateSessionWithOptionsAsync(sessionId, request, headers, runtime);
        }

    }
}
