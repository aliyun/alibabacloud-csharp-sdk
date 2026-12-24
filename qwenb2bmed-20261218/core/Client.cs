// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

using Tea;
using Tea.Utils;

using AlibabaCloud.SDK.QwenB2BMed20261218.Models;

namespace AlibabaCloud.SDK.QwenB2BMed20261218
{
    public class Client : AlibabaCloud.OpenApiClient.Client
    {

        public Client(AlibabaCloud.OpenApiClient.Models.Config config): base(config)
        {
            this._productId = "QwenB2BMed";
            AlibabaCloud.GatewayPop.Client gatewayClient = new AlibabaCloud.GatewayPop.Client();
            this._spi = gatewayClient;
            this._endpointRule = "regional";
            CheckConfig(config);
            this._endpoint = GetEndpoint("qwenb2bmed", _regionId, _endpointRule, _network, _suffix, _endpointMap, _endpoint);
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
        /// <para>Sends a query to the Qwen medical agent and retrieves the response.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation is designed for the Qwen Health agent and uses Alibaba Cloud OpenAPI authentication. Before calling this operation, you must activate the Qwen Health service through QwenB2BMed/OpenService.</description></item>
        /// <item><description>Non-streaming mode (responseStreaming: false) returns a complete JSON response, while streaming mode (responseStreaming: true) returns a Server-Sent Events (SSE) stream. Extended capabilities such as params.outputAudio are available only when activated for your account.</description></item>
        /// </list>
        /// <h2>Medical scenario selection (params.directAgent)</h2>
        /// <list type="bullet">
        /// <item><description><b>med_qa (Medical Q&amp;A)</b>: Supports plain text or image-text messages, multi-turn conversations, and the optional deepthink feature based on your authorization.</description></item>
        /// <item><description><b>medical_report (Single-turn PDF health report interpretation)</b>: <b>Supports only single-turn PDF interpretation</b>. Use a <b>new sessionId</b> and submit only one user message. The content array must contain both a non-empty text block and at least one file_url block. The fileUrl object must contain only the url field, which specifies a URL ending with .pdf that is accessible during service processing and can include signature parameters. <b>Images, historical messages, or requests with only files and no questions are not supported. The deepthink parameter is ignored.</b></description></item>
        /// </list>
        /// <h2>Minimum request and independent response examples</h2>
        /// <remarks>
        /// <para>Note: The automatic examples in the portal aggregate fields for various scenarios. Follow the examples below. When audio output is enabled, non-streaming responses may contain both audioFrames and a top-level error. For streaming responses, if an audio frame with type=&quot;error&quot; is received, treat the audio stream as failed. The example links use fictitious data.
        /// Plain text request for medical Q&amp;A (med_qa):</para>
        /// </remarks>
        /// <pre><code class="language-json">{
        ///   &quot;communication&quot;: { &quot;appId&quot;: &quot;my-app&quot;, &quot;requestId&quot;: &quot;med-qa-001&quot;, &quot;sessionId&quot;: &quot;med-qa-session-001&quot;, &quot;historyOwner&quot;: &quot;GATEWAY&quot; },
        ///   &quot;data&quot;: { &quot;messages&quot;: [{ &quot;role&quot;: &quot;user&quot;, &quot;content&quot;: &quot;What is the normal resting heart rate for adults?&quot; }] },
        ///   &quot;params&quot;: { &quot;directAgent&quot;: &quot;med_qa&quot;, &quot;responseStreaming&quot;: false }
        /// }
        /// </c></pre>
        /// <para>Single-turn PDF report interpretation request (medical_report. We recommend using a new sessionId with CLIENT and no history):</para>
        /// <pre><code class="language-json">{
        ///   &quot;communication&quot;: { &quot;appId&quot;: &quot;my-app&quot;, &quot;requestId&quot;: &quot;med-report-001&quot;, &quot;sessionId&quot;: &quot;med-report-session-001&quot;, &quot;historyOwner&quot;: &quot;CLIENT&quot; },
        ///   &quot;data&quot;: {
        ///     &quot;messages&quot;: [{
        ///       &quot;role&quot;: &quot;user&quot;,
        ///       &quot;content&quot;: [
        ///         { &quot;type&quot;: &quot;text&quot;, &quot;text&quot;: &quot;Please help me interpret the abnormal indicators in this health report.&quot; },
        ///         { &quot;type&quot;: &quot;file_url&quot;, &quot;fileUrl&quot;: { &quot;url&quot;: &quot;https://example.com/medical-report.pdf&quot; } }
        ///       ]
        ///     }]
        ///   },
        ///   &quot;params&quot;: { &quot;directAgent&quot;: &quot;medical_report&quot;, &quot;responseStreaming&quot;: false }
        /// }
        /// </c></pre>
        /// <para>Successful non-streaming response (med_qa, HTTP 200):</para>
        /// <pre><code class="language-json">{
        ///   &quot;communication&quot;: { &quot;requestId&quot;: &quot;med-qa-001&quot;, &quot;sessionId&quot;: &quot;med-qa-session-001&quot;, &quot;responseId&quot;: 0 },
        ///   &quot;data&quot;: {
        ///     &quot;messages&quot;: [
        ///       { &quot;mimeType&quot;: &quot;multi_load/iframe&quot;, &quot;status&quot;: &quot;complete&quot;, &quot;content&quot;: &quot;The normal resting heart rate for adults is typically 60 to 100 beats per minute.&quot;, &quot;metaData&quot;: { &quot;multiLoad&quot;: [] } }
        ///     ]
        ///   }
        /// }
        /// </c></pre>
        /// <para>Successful message snippet for report interpretation (the final frame of data.messages[] for medical_report. The placeholder corresponds to the card sourceSeq. Use content.display_list[].cdn_url to open the HTML report and preview_image_url to display the preview image. The three inner keys retain underscores):</para>
        /// <pre><code class="language-json">{
        ///   &quot;mimeType&quot;: &quot;multi_load/iframe&quot;,
        ///   &quot;status&quot;: &quot;complete&quot;,
        ///   &quot;content&quot;: &quot;The test report has been generated. [(claw_report_1)]&quot;,
        ///   &quot;metaData&quot;: {
        ///     &quot;multiLoad&quot;: [
        ///       {
        ///         &quot;type&quot;: &quot;claw_report&quot;,
        ///         &quot;sourceSeq&quot;: &quot;claw_report_1&quot;,
        ///         &quot;content&quot;: {
        ///           &quot;display_list&quot;: [
        ///             {
        ///               &quot;cdn_url&quot;: &quot;https://cdn.example.com/report.html&quot;,
        ///               &quot;preview_image_url&quot;: &quot;https://cdn.example.com/preview.png&quot;
        ///             }
        ///           ]
        ///         }
        ///       }
        ///     ]
        ///   }
        /// }
        /// </c></pre>
        /// <para>SSE streaming response (use only the new snapshot to overwrite the same body):</para>
        /// <pre><code class="language-text">data: {&quot;data&quot;:{&quot;messages&quot;:[{&quot;mimeType&quot;:&quot;multi_load/iframe&quot;,&quot;status&quot;:&quot;processing&quot;,&quot;content&quot;:&quot;The normal resting heart rate for adults&quot;}]}}
        /// event: complete
        /// data: {&quot;data&quot;:{&quot;messages&quot;:[{&quot;mimeType&quot;:&quot;multi_load/iframe&quot;,&quot;status&quot;:&quot;complete&quot;,&quot;content&quot;:&quot;The normal resting heart rate for adults is typically 60 to 100 beats per minute.&quot;}]}}
        /// </c></pre>
        /// <para>Failed response (such as HTTP 400):</para>
        /// <pre><code class="language-json">{
        ///   &quot;error&quot;: { &quot;code&quot;: &quot;INVALID_REQUEST_ERROR&quot;, &quot;message&quot;: &quot;params.directAgent is required&quot;, &quot;requestId&quot;: &quot;med-qa-001&quot; }
        /// }
        /// </c></pre>
        /// <h2>Conversation history, report cards, and content block rules</h2>
        /// <list type="bullet">
        /// <item><description><b>Conversation history (applies only to med_qa. medical_report is a single-turn call)</b>:<list type="bullet">
        /// <item><description><b>CLIENT</b>: The client maintains the conversation context. Submit the most recent N complete user/assistant Q&amp;A pairs in chronological order in data.messages, and append the current user message (which is not counted in the history turns. assistant messages contain only plain text). The upper limit is subject to the current application configuration. If the limit is exceeded, remove the earliest complete Q&amp;A pair.</description></item>
        /// <item><description><b>GATEWAY</b>: Submit only one user message for the current turn. The server manages and selects the most recent history based on the configuration. For follow-up conversations, keep historyOwner unchanged (switching it returns 409). Send requests serially for the same session.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description><b>Report card output</b>: The placeholder in the medical_report body (such as [(claw_report_1)]) corresponds to the claw_report card with the same sourceSeq in the final frame metaData.multiLoad[]. Retain the final frame, and display the HTML report by using content.display_list[].cdn_url and the PNG preview by using preview_image_url.</description></item>
        /// <item><description><b>Streaming and audio</b>: The SSE body is typically a cumulative snapshot. Use only the new snapshot to overwrite the same body. Retain the displayed body when encountering progress, cards, audio, or empty completion events. Do not use messages[].status to determine completion. You must process the event: complete data before ending the stream. If event: error is received, treat it as a failure immediately.</description></item>
        /// <item><description><b>Content block fields</b>:<table>
        /// <thead>
        /// <tr>
        /// <th>Field</th>
        /// <th>Type</th>
        /// <th>Applicable scenario</th>
        /// <th>Description</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>content[].type</td>
        /// <td>String</td>
        /// <td>Required when content blocks are used</td>
        /// <td>Set to text for text, image_url for images (only for med_qa), and file_url for PDFs (only for medical_report).</td>
        /// </tr>
        /// <tr>
        /// <td>content[].text</td>
        /// <td>String</td>
        /// <td>Required when type=text</td>
        /// <td>The text question. For medical_report, both non-empty text and file_url must be included.</td>
        /// </tr>
        /// <tr>
        /// <td>content[].imageUrl</td>
        /// <td>String / Object</td>
        /// <td>Required when type=image_url</td>
        /// <td>An HTTPS image URL or Base64 data URL accessible by the service. You can also pass {&quot;url&quot;: &quot;...&quot;}.</td>
        /// </tr>
        /// <tr>
        /// <td>content[].fileUrl</td>
        /// <td>Object</td>
        /// <td>Required when type=file_url</td>
        /// <td>Contains only the url field. Specify a .pdf link accessible during service processing.</td>
        /// </tr>
        /// </tbody></table>
        /// </description></item>
        /// </list>
        /// <h2>Error code reference</h2>
        /// <para>Determine business failures based on error.code instead of matching the text in error.message. For Alibaba Cloud POP faults, check Code, Message, and the x-acs-request-id response header.</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>HTTP status</th>
        /// <th>Error code</th>
        /// <th>Description and troubleshooting suggestions</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>400, 404, 413</td>
        /// <td>INVALID_REQUEST_ERROR</td>
        /// <td>Check the field types, params.directAgent, request ID, and image/PDF formats and paths. If the body or media is too large, reduce the size before you commit.</td>
        /// </tr>
        /// <tr>
        /// <td>401</td>
        /// <td>AUTHENTICATION_ERROR</td>
        /// <td>Authentication failed. Check your Alibaba Cloud AccessKey ID/AccessKey secret or STS credentials, request signature, UNIX timestamp, and nonce.</td>
        /// </tr>
        /// <tr>
        /// <td>403</td>
        /// <td>PERMISSION_ERROR</td>
        /// <td>Check the service activation status, appId, med_qa/medical_report authorization, and session ownership. Make sure that the account is not disabled.</td>
        /// </tr>
        /// <tr>
        /// <td>403</td>
        /// <td>INVALID_REQUEST_ERROR</td>
        /// <td>Check for missing or out-of-bounds parameters and content security moderation results. Correct the issues before resending.</td>
        /// </tr>
        /// <tr>
        /// <td>409</td>
        /// <td>INVALID_REQUEST_ERROR</td>
        /// <td>Wait for the in-flight request of the same session to complete. Check historyOwner (which cannot be switched) and duplicate commit situations.</td>
        /// </tr>
        /// <tr>
        /// <td>429</td>
        /// <td>QUOTA_EXCEED_ERROR</td>
        /// <td>Throttling or quota limit is triggered. Reduce the rate or concurrent requests, or check your quota.</td>
        /// </tr>
        /// <tr>
        /// <td>429, 500, 504</td>
        /// <td>SERVER_ERROR</td>
        /// <td>The service is temporarily not active, processing failed, or a timeout occurred. Record communication.requestId and x-acs-request-id, confirm the status of the original request, rewind, and perform a backoff retry. If Retry-After is present, wait for the specified number of seconds.</td>
        /// </tr>
        /// </tbody></table>
        /// </description>
        /// 
        /// <param name="request">
        /// MedicalAgentChatRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// MedicalAgentChatResponse
        /// </returns>
        public MedicalAgentChatResponse MedicalAgentChatWithOptions(MedicalAgentChatRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Communication))
            {
                body["communication"] = request.Communication;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Data))
            {
                body["data"] = request.Data;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Params))
            {
                body["params"] = request.Params;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "MedicalAgentChat",
                Version = "2026-12-18",
                Protocol = "HTTPS",
                Pathname = "/v1/api/medicalQa",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<MedicalAgentChatResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sends a query to the Qwen medical agent and retrieves the response.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation is designed for the Qwen Health agent and uses Alibaba Cloud OpenAPI authentication. Before calling this operation, you must activate the Qwen Health service through QwenB2BMed/OpenService.</description></item>
        /// <item><description>Non-streaming mode (responseStreaming: false) returns a complete JSON response, while streaming mode (responseStreaming: true) returns a Server-Sent Events (SSE) stream. Extended capabilities such as params.outputAudio are available only when activated for your account.</description></item>
        /// </list>
        /// <h2>Medical scenario selection (params.directAgent)</h2>
        /// <list type="bullet">
        /// <item><description><b>med_qa (Medical Q&amp;A)</b>: Supports plain text or image-text messages, multi-turn conversations, and the optional deepthink feature based on your authorization.</description></item>
        /// <item><description><b>medical_report (Single-turn PDF health report interpretation)</b>: <b>Supports only single-turn PDF interpretation</b>. Use a <b>new sessionId</b> and submit only one user message. The content array must contain both a non-empty text block and at least one file_url block. The fileUrl object must contain only the url field, which specifies a URL ending with .pdf that is accessible during service processing and can include signature parameters. <b>Images, historical messages, or requests with only files and no questions are not supported. The deepthink parameter is ignored.</b></description></item>
        /// </list>
        /// <h2>Minimum request and independent response examples</h2>
        /// <remarks>
        /// <para>Note: The automatic examples in the portal aggregate fields for various scenarios. Follow the examples below. When audio output is enabled, non-streaming responses may contain both audioFrames and a top-level error. For streaming responses, if an audio frame with type=&quot;error&quot; is received, treat the audio stream as failed. The example links use fictitious data.
        /// Plain text request for medical Q&amp;A (med_qa):</para>
        /// </remarks>
        /// <pre><code class="language-json">{
        ///   &quot;communication&quot;: { &quot;appId&quot;: &quot;my-app&quot;, &quot;requestId&quot;: &quot;med-qa-001&quot;, &quot;sessionId&quot;: &quot;med-qa-session-001&quot;, &quot;historyOwner&quot;: &quot;GATEWAY&quot; },
        ///   &quot;data&quot;: { &quot;messages&quot;: [{ &quot;role&quot;: &quot;user&quot;, &quot;content&quot;: &quot;What is the normal resting heart rate for adults?&quot; }] },
        ///   &quot;params&quot;: { &quot;directAgent&quot;: &quot;med_qa&quot;, &quot;responseStreaming&quot;: false }
        /// }
        /// </c></pre>
        /// <para>Single-turn PDF report interpretation request (medical_report. We recommend using a new sessionId with CLIENT and no history):</para>
        /// <pre><code class="language-json">{
        ///   &quot;communication&quot;: { &quot;appId&quot;: &quot;my-app&quot;, &quot;requestId&quot;: &quot;med-report-001&quot;, &quot;sessionId&quot;: &quot;med-report-session-001&quot;, &quot;historyOwner&quot;: &quot;CLIENT&quot; },
        ///   &quot;data&quot;: {
        ///     &quot;messages&quot;: [{
        ///       &quot;role&quot;: &quot;user&quot;,
        ///       &quot;content&quot;: [
        ///         { &quot;type&quot;: &quot;text&quot;, &quot;text&quot;: &quot;Please help me interpret the abnormal indicators in this health report.&quot; },
        ///         { &quot;type&quot;: &quot;file_url&quot;, &quot;fileUrl&quot;: { &quot;url&quot;: &quot;https://example.com/medical-report.pdf&quot; } }
        ///       ]
        ///     }]
        ///   },
        ///   &quot;params&quot;: { &quot;directAgent&quot;: &quot;medical_report&quot;, &quot;responseStreaming&quot;: false }
        /// }
        /// </c></pre>
        /// <para>Successful non-streaming response (med_qa, HTTP 200):</para>
        /// <pre><code class="language-json">{
        ///   &quot;communication&quot;: { &quot;requestId&quot;: &quot;med-qa-001&quot;, &quot;sessionId&quot;: &quot;med-qa-session-001&quot;, &quot;responseId&quot;: 0 },
        ///   &quot;data&quot;: {
        ///     &quot;messages&quot;: [
        ///       { &quot;mimeType&quot;: &quot;multi_load/iframe&quot;, &quot;status&quot;: &quot;complete&quot;, &quot;content&quot;: &quot;The normal resting heart rate for adults is typically 60 to 100 beats per minute.&quot;, &quot;metaData&quot;: { &quot;multiLoad&quot;: [] } }
        ///     ]
        ///   }
        /// }
        /// </c></pre>
        /// <para>Successful message snippet for report interpretation (the final frame of data.messages[] for medical_report. The placeholder corresponds to the card sourceSeq. Use content.display_list[].cdn_url to open the HTML report and preview_image_url to display the preview image. The three inner keys retain underscores):</para>
        /// <pre><code class="language-json">{
        ///   &quot;mimeType&quot;: &quot;multi_load/iframe&quot;,
        ///   &quot;status&quot;: &quot;complete&quot;,
        ///   &quot;content&quot;: &quot;The test report has been generated. [(claw_report_1)]&quot;,
        ///   &quot;metaData&quot;: {
        ///     &quot;multiLoad&quot;: [
        ///       {
        ///         &quot;type&quot;: &quot;claw_report&quot;,
        ///         &quot;sourceSeq&quot;: &quot;claw_report_1&quot;,
        ///         &quot;content&quot;: {
        ///           &quot;display_list&quot;: [
        ///             {
        ///               &quot;cdn_url&quot;: &quot;https://cdn.example.com/report.html&quot;,
        ///               &quot;preview_image_url&quot;: &quot;https://cdn.example.com/preview.png&quot;
        ///             }
        ///           ]
        ///         }
        ///       }
        ///     ]
        ///   }
        /// }
        /// </c></pre>
        /// <para>SSE streaming response (use only the new snapshot to overwrite the same body):</para>
        /// <pre><code class="language-text">data: {&quot;data&quot;:{&quot;messages&quot;:[{&quot;mimeType&quot;:&quot;multi_load/iframe&quot;,&quot;status&quot;:&quot;processing&quot;,&quot;content&quot;:&quot;The normal resting heart rate for adults&quot;}]}}
        /// event: complete
        /// data: {&quot;data&quot;:{&quot;messages&quot;:[{&quot;mimeType&quot;:&quot;multi_load/iframe&quot;,&quot;status&quot;:&quot;complete&quot;,&quot;content&quot;:&quot;The normal resting heart rate for adults is typically 60 to 100 beats per minute.&quot;}]}}
        /// </c></pre>
        /// <para>Failed response (such as HTTP 400):</para>
        /// <pre><code class="language-json">{
        ///   &quot;error&quot;: { &quot;code&quot;: &quot;INVALID_REQUEST_ERROR&quot;, &quot;message&quot;: &quot;params.directAgent is required&quot;, &quot;requestId&quot;: &quot;med-qa-001&quot; }
        /// }
        /// </c></pre>
        /// <h2>Conversation history, report cards, and content block rules</h2>
        /// <list type="bullet">
        /// <item><description><b>Conversation history (applies only to med_qa. medical_report is a single-turn call)</b>:<list type="bullet">
        /// <item><description><b>CLIENT</b>: The client maintains the conversation context. Submit the most recent N complete user/assistant Q&amp;A pairs in chronological order in data.messages, and append the current user message (which is not counted in the history turns. assistant messages contain only plain text). The upper limit is subject to the current application configuration. If the limit is exceeded, remove the earliest complete Q&amp;A pair.</description></item>
        /// <item><description><b>GATEWAY</b>: Submit only one user message for the current turn. The server manages and selects the most recent history based on the configuration. For follow-up conversations, keep historyOwner unchanged (switching it returns 409). Send requests serially for the same session.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description><b>Report card output</b>: The placeholder in the medical_report body (such as [(claw_report_1)]) corresponds to the claw_report card with the same sourceSeq in the final frame metaData.multiLoad[]. Retain the final frame, and display the HTML report by using content.display_list[].cdn_url and the PNG preview by using preview_image_url.</description></item>
        /// <item><description><b>Streaming and audio</b>: The SSE body is typically a cumulative snapshot. Use only the new snapshot to overwrite the same body. Retain the displayed body when encountering progress, cards, audio, or empty completion events. Do not use messages[].status to determine completion. You must process the event: complete data before ending the stream. If event: error is received, treat it as a failure immediately.</description></item>
        /// <item><description><b>Content block fields</b>:<table>
        /// <thead>
        /// <tr>
        /// <th>Field</th>
        /// <th>Type</th>
        /// <th>Applicable scenario</th>
        /// <th>Description</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>content[].type</td>
        /// <td>String</td>
        /// <td>Required when content blocks are used</td>
        /// <td>Set to text for text, image_url for images (only for med_qa), and file_url for PDFs (only for medical_report).</td>
        /// </tr>
        /// <tr>
        /// <td>content[].text</td>
        /// <td>String</td>
        /// <td>Required when type=text</td>
        /// <td>The text question. For medical_report, both non-empty text and file_url must be included.</td>
        /// </tr>
        /// <tr>
        /// <td>content[].imageUrl</td>
        /// <td>String / Object</td>
        /// <td>Required when type=image_url</td>
        /// <td>An HTTPS image URL or Base64 data URL accessible by the service. You can also pass {&quot;url&quot;: &quot;...&quot;}.</td>
        /// </tr>
        /// <tr>
        /// <td>content[].fileUrl</td>
        /// <td>Object</td>
        /// <td>Required when type=file_url</td>
        /// <td>Contains only the url field. Specify a .pdf link accessible during service processing.</td>
        /// </tr>
        /// </tbody></table>
        /// </description></item>
        /// </list>
        /// <h2>Error code reference</h2>
        /// <para>Determine business failures based on error.code instead of matching the text in error.message. For Alibaba Cloud POP faults, check Code, Message, and the x-acs-request-id response header.</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>HTTP status</th>
        /// <th>Error code</th>
        /// <th>Description and troubleshooting suggestions</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>400, 404, 413</td>
        /// <td>INVALID_REQUEST_ERROR</td>
        /// <td>Check the field types, params.directAgent, request ID, and image/PDF formats and paths. If the body or media is too large, reduce the size before you commit.</td>
        /// </tr>
        /// <tr>
        /// <td>401</td>
        /// <td>AUTHENTICATION_ERROR</td>
        /// <td>Authentication failed. Check your Alibaba Cloud AccessKey ID/AccessKey secret or STS credentials, request signature, UNIX timestamp, and nonce.</td>
        /// </tr>
        /// <tr>
        /// <td>403</td>
        /// <td>PERMISSION_ERROR</td>
        /// <td>Check the service activation status, appId, med_qa/medical_report authorization, and session ownership. Make sure that the account is not disabled.</td>
        /// </tr>
        /// <tr>
        /// <td>403</td>
        /// <td>INVALID_REQUEST_ERROR</td>
        /// <td>Check for missing or out-of-bounds parameters and content security moderation results. Correct the issues before resending.</td>
        /// </tr>
        /// <tr>
        /// <td>409</td>
        /// <td>INVALID_REQUEST_ERROR</td>
        /// <td>Wait for the in-flight request of the same session to complete. Check historyOwner (which cannot be switched) and duplicate commit situations.</td>
        /// </tr>
        /// <tr>
        /// <td>429</td>
        /// <td>QUOTA_EXCEED_ERROR</td>
        /// <td>Throttling or quota limit is triggered. Reduce the rate or concurrent requests, or check your quota.</td>
        /// </tr>
        /// <tr>
        /// <td>429, 500, 504</td>
        /// <td>SERVER_ERROR</td>
        /// <td>The service is temporarily not active, processing failed, or a timeout occurred. Record communication.requestId and x-acs-request-id, confirm the status of the original request, rewind, and perform a backoff retry. If Retry-After is present, wait for the specified number of seconds.</td>
        /// </tr>
        /// </tbody></table>
        /// </description>
        /// 
        /// <param name="request">
        /// MedicalAgentChatRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// MedicalAgentChatResponse
        /// </returns>
        public async Task<MedicalAgentChatResponse> MedicalAgentChatWithOptionsAsync(MedicalAgentChatRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Communication))
            {
                body["communication"] = request.Communication;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Data))
            {
                body["data"] = request.Data;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Params))
            {
                body["params"] = request.Params;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "MedicalAgentChat",
                Version = "2026-12-18",
                Protocol = "HTTPS",
                Pathname = "/v1/api/medicalQa",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<MedicalAgentChatResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sends a query to the Qwen medical agent and retrieves the response.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation is designed for the Qwen Health agent and uses Alibaba Cloud OpenAPI authentication. Before calling this operation, you must activate the Qwen Health service through QwenB2BMed/OpenService.</description></item>
        /// <item><description>Non-streaming mode (responseStreaming: false) returns a complete JSON response, while streaming mode (responseStreaming: true) returns a Server-Sent Events (SSE) stream. Extended capabilities such as params.outputAudio are available only when activated for your account.</description></item>
        /// </list>
        /// <h2>Medical scenario selection (params.directAgent)</h2>
        /// <list type="bullet">
        /// <item><description><b>med_qa (Medical Q&amp;A)</b>: Supports plain text or image-text messages, multi-turn conversations, and the optional deepthink feature based on your authorization.</description></item>
        /// <item><description><b>medical_report (Single-turn PDF health report interpretation)</b>: <b>Supports only single-turn PDF interpretation</b>. Use a <b>new sessionId</b> and submit only one user message. The content array must contain both a non-empty text block and at least one file_url block. The fileUrl object must contain only the url field, which specifies a URL ending with .pdf that is accessible during service processing and can include signature parameters. <b>Images, historical messages, or requests with only files and no questions are not supported. The deepthink parameter is ignored.</b></description></item>
        /// </list>
        /// <h2>Minimum request and independent response examples</h2>
        /// <remarks>
        /// <para>Note: The automatic examples in the portal aggregate fields for various scenarios. Follow the examples below. When audio output is enabled, non-streaming responses may contain both audioFrames and a top-level error. For streaming responses, if an audio frame with type=&quot;error&quot; is received, treat the audio stream as failed. The example links use fictitious data.
        /// Plain text request for medical Q&amp;A (med_qa):</para>
        /// </remarks>
        /// <pre><code class="language-json">{
        ///   &quot;communication&quot;: { &quot;appId&quot;: &quot;my-app&quot;, &quot;requestId&quot;: &quot;med-qa-001&quot;, &quot;sessionId&quot;: &quot;med-qa-session-001&quot;, &quot;historyOwner&quot;: &quot;GATEWAY&quot; },
        ///   &quot;data&quot;: { &quot;messages&quot;: [{ &quot;role&quot;: &quot;user&quot;, &quot;content&quot;: &quot;What is the normal resting heart rate for adults?&quot; }] },
        ///   &quot;params&quot;: { &quot;directAgent&quot;: &quot;med_qa&quot;, &quot;responseStreaming&quot;: false }
        /// }
        /// </c></pre>
        /// <para>Single-turn PDF report interpretation request (medical_report. We recommend using a new sessionId with CLIENT and no history):</para>
        /// <pre><code class="language-json">{
        ///   &quot;communication&quot;: { &quot;appId&quot;: &quot;my-app&quot;, &quot;requestId&quot;: &quot;med-report-001&quot;, &quot;sessionId&quot;: &quot;med-report-session-001&quot;, &quot;historyOwner&quot;: &quot;CLIENT&quot; },
        ///   &quot;data&quot;: {
        ///     &quot;messages&quot;: [{
        ///       &quot;role&quot;: &quot;user&quot;,
        ///       &quot;content&quot;: [
        ///         { &quot;type&quot;: &quot;text&quot;, &quot;text&quot;: &quot;Please help me interpret the abnormal indicators in this health report.&quot; },
        ///         { &quot;type&quot;: &quot;file_url&quot;, &quot;fileUrl&quot;: { &quot;url&quot;: &quot;https://example.com/medical-report.pdf&quot; } }
        ///       ]
        ///     }]
        ///   },
        ///   &quot;params&quot;: { &quot;directAgent&quot;: &quot;medical_report&quot;, &quot;responseStreaming&quot;: false }
        /// }
        /// </c></pre>
        /// <para>Successful non-streaming response (med_qa, HTTP 200):</para>
        /// <pre><code class="language-json">{
        ///   &quot;communication&quot;: { &quot;requestId&quot;: &quot;med-qa-001&quot;, &quot;sessionId&quot;: &quot;med-qa-session-001&quot;, &quot;responseId&quot;: 0 },
        ///   &quot;data&quot;: {
        ///     &quot;messages&quot;: [
        ///       { &quot;mimeType&quot;: &quot;multi_load/iframe&quot;, &quot;status&quot;: &quot;complete&quot;, &quot;content&quot;: &quot;The normal resting heart rate for adults is typically 60 to 100 beats per minute.&quot;, &quot;metaData&quot;: { &quot;multiLoad&quot;: [] } }
        ///     ]
        ///   }
        /// }
        /// </c></pre>
        /// <para>Successful message snippet for report interpretation (the final frame of data.messages[] for medical_report. The placeholder corresponds to the card sourceSeq. Use content.display_list[].cdn_url to open the HTML report and preview_image_url to display the preview image. The three inner keys retain underscores):</para>
        /// <pre><code class="language-json">{
        ///   &quot;mimeType&quot;: &quot;multi_load/iframe&quot;,
        ///   &quot;status&quot;: &quot;complete&quot;,
        ///   &quot;content&quot;: &quot;The test report has been generated. [(claw_report_1)]&quot;,
        ///   &quot;metaData&quot;: {
        ///     &quot;multiLoad&quot;: [
        ///       {
        ///         &quot;type&quot;: &quot;claw_report&quot;,
        ///         &quot;sourceSeq&quot;: &quot;claw_report_1&quot;,
        ///         &quot;content&quot;: {
        ///           &quot;display_list&quot;: [
        ///             {
        ///               &quot;cdn_url&quot;: &quot;https://cdn.example.com/report.html&quot;,
        ///               &quot;preview_image_url&quot;: &quot;https://cdn.example.com/preview.png&quot;
        ///             }
        ///           ]
        ///         }
        ///       }
        ///     ]
        ///   }
        /// }
        /// </c></pre>
        /// <para>SSE streaming response (use only the new snapshot to overwrite the same body):</para>
        /// <pre><code class="language-text">data: {&quot;data&quot;:{&quot;messages&quot;:[{&quot;mimeType&quot;:&quot;multi_load/iframe&quot;,&quot;status&quot;:&quot;processing&quot;,&quot;content&quot;:&quot;The normal resting heart rate for adults&quot;}]}}
        /// event: complete
        /// data: {&quot;data&quot;:{&quot;messages&quot;:[{&quot;mimeType&quot;:&quot;multi_load/iframe&quot;,&quot;status&quot;:&quot;complete&quot;,&quot;content&quot;:&quot;The normal resting heart rate for adults is typically 60 to 100 beats per minute.&quot;}]}}
        /// </c></pre>
        /// <para>Failed response (such as HTTP 400):</para>
        /// <pre><code class="language-json">{
        ///   &quot;error&quot;: { &quot;code&quot;: &quot;INVALID_REQUEST_ERROR&quot;, &quot;message&quot;: &quot;params.directAgent is required&quot;, &quot;requestId&quot;: &quot;med-qa-001&quot; }
        /// }
        /// </c></pre>
        /// <h2>Conversation history, report cards, and content block rules</h2>
        /// <list type="bullet">
        /// <item><description><b>Conversation history (applies only to med_qa. medical_report is a single-turn call)</b>:<list type="bullet">
        /// <item><description><b>CLIENT</b>: The client maintains the conversation context. Submit the most recent N complete user/assistant Q&amp;A pairs in chronological order in data.messages, and append the current user message (which is not counted in the history turns. assistant messages contain only plain text). The upper limit is subject to the current application configuration. If the limit is exceeded, remove the earliest complete Q&amp;A pair.</description></item>
        /// <item><description><b>GATEWAY</b>: Submit only one user message for the current turn. The server manages and selects the most recent history based on the configuration. For follow-up conversations, keep historyOwner unchanged (switching it returns 409). Send requests serially for the same session.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description><b>Report card output</b>: The placeholder in the medical_report body (such as [(claw_report_1)]) corresponds to the claw_report card with the same sourceSeq in the final frame metaData.multiLoad[]. Retain the final frame, and display the HTML report by using content.display_list[].cdn_url and the PNG preview by using preview_image_url.</description></item>
        /// <item><description><b>Streaming and audio</b>: The SSE body is typically a cumulative snapshot. Use only the new snapshot to overwrite the same body. Retain the displayed body when encountering progress, cards, audio, or empty completion events. Do not use messages[].status to determine completion. You must process the event: complete data before ending the stream. If event: error is received, treat it as a failure immediately.</description></item>
        /// <item><description><b>Content block fields</b>:<table>
        /// <thead>
        /// <tr>
        /// <th>Field</th>
        /// <th>Type</th>
        /// <th>Applicable scenario</th>
        /// <th>Description</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>content[].type</td>
        /// <td>String</td>
        /// <td>Required when content blocks are used</td>
        /// <td>Set to text for text, image_url for images (only for med_qa), and file_url for PDFs (only for medical_report).</td>
        /// </tr>
        /// <tr>
        /// <td>content[].text</td>
        /// <td>String</td>
        /// <td>Required when type=text</td>
        /// <td>The text question. For medical_report, both non-empty text and file_url must be included.</td>
        /// </tr>
        /// <tr>
        /// <td>content[].imageUrl</td>
        /// <td>String / Object</td>
        /// <td>Required when type=image_url</td>
        /// <td>An HTTPS image URL or Base64 data URL accessible by the service. You can also pass {&quot;url&quot;: &quot;...&quot;}.</td>
        /// </tr>
        /// <tr>
        /// <td>content[].fileUrl</td>
        /// <td>Object</td>
        /// <td>Required when type=file_url</td>
        /// <td>Contains only the url field. Specify a .pdf link accessible during service processing.</td>
        /// </tr>
        /// </tbody></table>
        /// </description></item>
        /// </list>
        /// <h2>Error code reference</h2>
        /// <para>Determine business failures based on error.code instead of matching the text in error.message. For Alibaba Cloud POP faults, check Code, Message, and the x-acs-request-id response header.</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>HTTP status</th>
        /// <th>Error code</th>
        /// <th>Description and troubleshooting suggestions</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>400, 404, 413</td>
        /// <td>INVALID_REQUEST_ERROR</td>
        /// <td>Check the field types, params.directAgent, request ID, and image/PDF formats and paths. If the body or media is too large, reduce the size before you commit.</td>
        /// </tr>
        /// <tr>
        /// <td>401</td>
        /// <td>AUTHENTICATION_ERROR</td>
        /// <td>Authentication failed. Check your Alibaba Cloud AccessKey ID/AccessKey secret or STS credentials, request signature, UNIX timestamp, and nonce.</td>
        /// </tr>
        /// <tr>
        /// <td>403</td>
        /// <td>PERMISSION_ERROR</td>
        /// <td>Check the service activation status, appId, med_qa/medical_report authorization, and session ownership. Make sure that the account is not disabled.</td>
        /// </tr>
        /// <tr>
        /// <td>403</td>
        /// <td>INVALID_REQUEST_ERROR</td>
        /// <td>Check for missing or out-of-bounds parameters and content security moderation results. Correct the issues before resending.</td>
        /// </tr>
        /// <tr>
        /// <td>409</td>
        /// <td>INVALID_REQUEST_ERROR</td>
        /// <td>Wait for the in-flight request of the same session to complete. Check historyOwner (which cannot be switched) and duplicate commit situations.</td>
        /// </tr>
        /// <tr>
        /// <td>429</td>
        /// <td>QUOTA_EXCEED_ERROR</td>
        /// <td>Throttling or quota limit is triggered. Reduce the rate or concurrent requests, or check your quota.</td>
        /// </tr>
        /// <tr>
        /// <td>429, 500, 504</td>
        /// <td>SERVER_ERROR</td>
        /// <td>The service is temporarily not active, processing failed, or a timeout occurred. Record communication.requestId and x-acs-request-id, confirm the status of the original request, rewind, and perform a backoff retry. If Retry-After is present, wait for the specified number of seconds.</td>
        /// </tr>
        /// </tbody></table>
        /// </description>
        /// 
        /// <param name="request">
        /// MedicalAgentChatRequest
        /// </param>
        /// 
        /// <returns>
        /// MedicalAgentChatResponse
        /// </returns>
        public MedicalAgentChatResponse MedicalAgentChat(MedicalAgentChatRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return MedicalAgentChatWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sends a query to the Qwen medical agent and retrieves the response.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation is designed for the Qwen Health agent and uses Alibaba Cloud OpenAPI authentication. Before calling this operation, you must activate the Qwen Health service through QwenB2BMed/OpenService.</description></item>
        /// <item><description>Non-streaming mode (responseStreaming: false) returns a complete JSON response, while streaming mode (responseStreaming: true) returns a Server-Sent Events (SSE) stream. Extended capabilities such as params.outputAudio are available only when activated for your account.</description></item>
        /// </list>
        /// <h2>Medical scenario selection (params.directAgent)</h2>
        /// <list type="bullet">
        /// <item><description><b>med_qa (Medical Q&amp;A)</b>: Supports plain text or image-text messages, multi-turn conversations, and the optional deepthink feature based on your authorization.</description></item>
        /// <item><description><b>medical_report (Single-turn PDF health report interpretation)</b>: <b>Supports only single-turn PDF interpretation</b>. Use a <b>new sessionId</b> and submit only one user message. The content array must contain both a non-empty text block and at least one file_url block. The fileUrl object must contain only the url field, which specifies a URL ending with .pdf that is accessible during service processing and can include signature parameters. <b>Images, historical messages, or requests with only files and no questions are not supported. The deepthink parameter is ignored.</b></description></item>
        /// </list>
        /// <h2>Minimum request and independent response examples</h2>
        /// <remarks>
        /// <para>Note: The automatic examples in the portal aggregate fields for various scenarios. Follow the examples below. When audio output is enabled, non-streaming responses may contain both audioFrames and a top-level error. For streaming responses, if an audio frame with type=&quot;error&quot; is received, treat the audio stream as failed. The example links use fictitious data.
        /// Plain text request for medical Q&amp;A (med_qa):</para>
        /// </remarks>
        /// <pre><code class="language-json">{
        ///   &quot;communication&quot;: { &quot;appId&quot;: &quot;my-app&quot;, &quot;requestId&quot;: &quot;med-qa-001&quot;, &quot;sessionId&quot;: &quot;med-qa-session-001&quot;, &quot;historyOwner&quot;: &quot;GATEWAY&quot; },
        ///   &quot;data&quot;: { &quot;messages&quot;: [{ &quot;role&quot;: &quot;user&quot;, &quot;content&quot;: &quot;What is the normal resting heart rate for adults?&quot; }] },
        ///   &quot;params&quot;: { &quot;directAgent&quot;: &quot;med_qa&quot;, &quot;responseStreaming&quot;: false }
        /// }
        /// </c></pre>
        /// <para>Single-turn PDF report interpretation request (medical_report. We recommend using a new sessionId with CLIENT and no history):</para>
        /// <pre><code class="language-json">{
        ///   &quot;communication&quot;: { &quot;appId&quot;: &quot;my-app&quot;, &quot;requestId&quot;: &quot;med-report-001&quot;, &quot;sessionId&quot;: &quot;med-report-session-001&quot;, &quot;historyOwner&quot;: &quot;CLIENT&quot; },
        ///   &quot;data&quot;: {
        ///     &quot;messages&quot;: [{
        ///       &quot;role&quot;: &quot;user&quot;,
        ///       &quot;content&quot;: [
        ///         { &quot;type&quot;: &quot;text&quot;, &quot;text&quot;: &quot;Please help me interpret the abnormal indicators in this health report.&quot; },
        ///         { &quot;type&quot;: &quot;file_url&quot;, &quot;fileUrl&quot;: { &quot;url&quot;: &quot;https://example.com/medical-report.pdf&quot; } }
        ///       ]
        ///     }]
        ///   },
        ///   &quot;params&quot;: { &quot;directAgent&quot;: &quot;medical_report&quot;, &quot;responseStreaming&quot;: false }
        /// }
        /// </c></pre>
        /// <para>Successful non-streaming response (med_qa, HTTP 200):</para>
        /// <pre><code class="language-json">{
        ///   &quot;communication&quot;: { &quot;requestId&quot;: &quot;med-qa-001&quot;, &quot;sessionId&quot;: &quot;med-qa-session-001&quot;, &quot;responseId&quot;: 0 },
        ///   &quot;data&quot;: {
        ///     &quot;messages&quot;: [
        ///       { &quot;mimeType&quot;: &quot;multi_load/iframe&quot;, &quot;status&quot;: &quot;complete&quot;, &quot;content&quot;: &quot;The normal resting heart rate for adults is typically 60 to 100 beats per minute.&quot;, &quot;metaData&quot;: { &quot;multiLoad&quot;: [] } }
        ///     ]
        ///   }
        /// }
        /// </c></pre>
        /// <para>Successful message snippet for report interpretation (the final frame of data.messages[] for medical_report. The placeholder corresponds to the card sourceSeq. Use content.display_list[].cdn_url to open the HTML report and preview_image_url to display the preview image. The three inner keys retain underscores):</para>
        /// <pre><code class="language-json">{
        ///   &quot;mimeType&quot;: &quot;multi_load/iframe&quot;,
        ///   &quot;status&quot;: &quot;complete&quot;,
        ///   &quot;content&quot;: &quot;The test report has been generated. [(claw_report_1)]&quot;,
        ///   &quot;metaData&quot;: {
        ///     &quot;multiLoad&quot;: [
        ///       {
        ///         &quot;type&quot;: &quot;claw_report&quot;,
        ///         &quot;sourceSeq&quot;: &quot;claw_report_1&quot;,
        ///         &quot;content&quot;: {
        ///           &quot;display_list&quot;: [
        ///             {
        ///               &quot;cdn_url&quot;: &quot;https://cdn.example.com/report.html&quot;,
        ///               &quot;preview_image_url&quot;: &quot;https://cdn.example.com/preview.png&quot;
        ///             }
        ///           ]
        ///         }
        ///       }
        ///     ]
        ///   }
        /// }
        /// </c></pre>
        /// <para>SSE streaming response (use only the new snapshot to overwrite the same body):</para>
        /// <pre><code class="language-text">data: {&quot;data&quot;:{&quot;messages&quot;:[{&quot;mimeType&quot;:&quot;multi_load/iframe&quot;,&quot;status&quot;:&quot;processing&quot;,&quot;content&quot;:&quot;The normal resting heart rate for adults&quot;}]}}
        /// event: complete
        /// data: {&quot;data&quot;:{&quot;messages&quot;:[{&quot;mimeType&quot;:&quot;multi_load/iframe&quot;,&quot;status&quot;:&quot;complete&quot;,&quot;content&quot;:&quot;The normal resting heart rate for adults is typically 60 to 100 beats per minute.&quot;}]}}
        /// </c></pre>
        /// <para>Failed response (such as HTTP 400):</para>
        /// <pre><code class="language-json">{
        ///   &quot;error&quot;: { &quot;code&quot;: &quot;INVALID_REQUEST_ERROR&quot;, &quot;message&quot;: &quot;params.directAgent is required&quot;, &quot;requestId&quot;: &quot;med-qa-001&quot; }
        /// }
        /// </c></pre>
        /// <h2>Conversation history, report cards, and content block rules</h2>
        /// <list type="bullet">
        /// <item><description><b>Conversation history (applies only to med_qa. medical_report is a single-turn call)</b>:<list type="bullet">
        /// <item><description><b>CLIENT</b>: The client maintains the conversation context. Submit the most recent N complete user/assistant Q&amp;A pairs in chronological order in data.messages, and append the current user message (which is not counted in the history turns. assistant messages contain only plain text). The upper limit is subject to the current application configuration. If the limit is exceeded, remove the earliest complete Q&amp;A pair.</description></item>
        /// <item><description><b>GATEWAY</b>: Submit only one user message for the current turn. The server manages and selects the most recent history based on the configuration. For follow-up conversations, keep historyOwner unchanged (switching it returns 409). Send requests serially for the same session.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description><b>Report card output</b>: The placeholder in the medical_report body (such as [(claw_report_1)]) corresponds to the claw_report card with the same sourceSeq in the final frame metaData.multiLoad[]. Retain the final frame, and display the HTML report by using content.display_list[].cdn_url and the PNG preview by using preview_image_url.</description></item>
        /// <item><description><b>Streaming and audio</b>: The SSE body is typically a cumulative snapshot. Use only the new snapshot to overwrite the same body. Retain the displayed body when encountering progress, cards, audio, or empty completion events. Do not use messages[].status to determine completion. You must process the event: complete data before ending the stream. If event: error is received, treat it as a failure immediately.</description></item>
        /// <item><description><b>Content block fields</b>:<table>
        /// <thead>
        /// <tr>
        /// <th>Field</th>
        /// <th>Type</th>
        /// <th>Applicable scenario</th>
        /// <th>Description</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>content[].type</td>
        /// <td>String</td>
        /// <td>Required when content blocks are used</td>
        /// <td>Set to text for text, image_url for images (only for med_qa), and file_url for PDFs (only for medical_report).</td>
        /// </tr>
        /// <tr>
        /// <td>content[].text</td>
        /// <td>String</td>
        /// <td>Required when type=text</td>
        /// <td>The text question. For medical_report, both non-empty text and file_url must be included.</td>
        /// </tr>
        /// <tr>
        /// <td>content[].imageUrl</td>
        /// <td>String / Object</td>
        /// <td>Required when type=image_url</td>
        /// <td>An HTTPS image URL or Base64 data URL accessible by the service. You can also pass {&quot;url&quot;: &quot;...&quot;}.</td>
        /// </tr>
        /// <tr>
        /// <td>content[].fileUrl</td>
        /// <td>Object</td>
        /// <td>Required when type=file_url</td>
        /// <td>Contains only the url field. Specify a .pdf link accessible during service processing.</td>
        /// </tr>
        /// </tbody></table>
        /// </description></item>
        /// </list>
        /// <h2>Error code reference</h2>
        /// <para>Determine business failures based on error.code instead of matching the text in error.message. For Alibaba Cloud POP faults, check Code, Message, and the x-acs-request-id response header.</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>HTTP status</th>
        /// <th>Error code</th>
        /// <th>Description and troubleshooting suggestions</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>400, 404, 413</td>
        /// <td>INVALID_REQUEST_ERROR</td>
        /// <td>Check the field types, params.directAgent, request ID, and image/PDF formats and paths. If the body or media is too large, reduce the size before you commit.</td>
        /// </tr>
        /// <tr>
        /// <td>401</td>
        /// <td>AUTHENTICATION_ERROR</td>
        /// <td>Authentication failed. Check your Alibaba Cloud AccessKey ID/AccessKey secret or STS credentials, request signature, UNIX timestamp, and nonce.</td>
        /// </tr>
        /// <tr>
        /// <td>403</td>
        /// <td>PERMISSION_ERROR</td>
        /// <td>Check the service activation status, appId, med_qa/medical_report authorization, and session ownership. Make sure that the account is not disabled.</td>
        /// </tr>
        /// <tr>
        /// <td>403</td>
        /// <td>INVALID_REQUEST_ERROR</td>
        /// <td>Check for missing or out-of-bounds parameters and content security moderation results. Correct the issues before resending.</td>
        /// </tr>
        /// <tr>
        /// <td>409</td>
        /// <td>INVALID_REQUEST_ERROR</td>
        /// <td>Wait for the in-flight request of the same session to complete. Check historyOwner (which cannot be switched) and duplicate commit situations.</td>
        /// </tr>
        /// <tr>
        /// <td>429</td>
        /// <td>QUOTA_EXCEED_ERROR</td>
        /// <td>Throttling or quota limit is triggered. Reduce the rate or concurrent requests, or check your quota.</td>
        /// </tr>
        /// <tr>
        /// <td>429, 500, 504</td>
        /// <td>SERVER_ERROR</td>
        /// <td>The service is temporarily not active, processing failed, or a timeout occurred. Record communication.requestId and x-acs-request-id, confirm the status of the original request, rewind, and perform a backoff retry. If Retry-After is present, wait for the specified number of seconds.</td>
        /// </tr>
        /// </tbody></table>
        /// </description>
        /// 
        /// <param name="request">
        /// MedicalAgentChatRequest
        /// </param>
        /// 
        /// <returns>
        /// MedicalAgentChatResponse
        /// </returns>
        public async Task<MedicalAgentChatResponse> MedicalAgentChatAsync(MedicalAgentChatRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await MedicalAgentChatWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs inference using a specified medical model.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request instructions</h2>
        /// <list type="bullet">
        /// <item><description>Directly invokes the Qwen healthcare large language model for text or image-text inference by using Alibaba Cloud OpenAPI authentication. Before you call this API, you must activate the Qwen healthcare service by using <c>QwenB2BMed / OpenService</c>.</description></item>
        /// <item><description>In non-streaming mode (<c>responseStreaming: false</c>), a complete JSON object is returned. In streaming mode (<c>responseStreaming: true</c>), a Server-Sent Events (SSE) event stream is returned. For the types and usage of each field in <c>params</c>, see Appendix A.</description></item>
        /// </list>
        /// <h2>Model selection and parameter limits</h2>
        /// <list type="bullet">
        /// <item><description><b><c>params.modelName</c> is required</b>: Specify the full name of a model activated for your account. Do not include leading or trailing spaces. The list of available models depends on your activation status or service support. Example values are not guaranteed to be activated by default for all accounts. <b>Do not specify <c>params.directAgent</c> at the same time.</b></description></item>
        /// <item><description><b>Model differences and parameter boundaries</b>: Capabilities vary across models. For example, <c>med_qwen4-vl-125</c> returns text responses and ignores the deep thinking switch. Do not directly apply the sampling, agent, or extension parameters of <c>Chat</c> to this API. Capabilities such as <c>outputAudio</c> depend on the services activated for your account.</description></item>
        /// </list>
        /// <h2>Minimum request and standalone response examples</h2>
        /// <remarks>
        /// <para>Note: The automatic examples in the console summarize fields for various scenarios. Follow the examples below. When audio output is enabled, non-streaming responses may contain both <c>audioFrames</c> and a top-level <c>error</c>. For streaming responses, if an audio frame with <c>type=&quot;error&quot;</c> is received, treat the audio stream as failed.
        /// Minimum plain text inference request:</para>
        /// </remarks>
        /// <pre><code class="language-json">{
        ///   &quot;communication&quot;: { &quot;appId&quot;: &quot;my-app&quot;, &quot;requestId&quot;: &quot;med-model-001&quot;, &quot;sessionId&quot;: &quot;med-model-session-001&quot;, &quot;historyOwner&quot;: &quot;GATEWAY&quot; },
        ///   &quot;data&quot;: { &quot;messages&quot;: [{ &quot;role&quot;: &quot;user&quot;, &quot;content&quot;: &quot;What are the common causes of low hemoglobin in a complete blood count?&quot; }] },
        ///   &quot;params&quot;: { &quot;modelName&quot;: &quot;med_qwen4-vl-125&quot;, &quot;responseStreaming&quot;: false }
        /// }
        /// </c></pre>
        /// <para>Successful non-streaming response (HTTP <c>200</c>. For standard inference, focus only on the <c>content</c> in the body):</para>
        /// <pre><code class="language-json">{
        ///   &quot;communication&quot;: { &quot;requestId&quot;: &quot;med-model-001&quot;, &quot;sessionId&quot;: &quot;med-model-session-001&quot;, &quot;responseId&quot;: 0 },
        ///   &quot;data&quot;: {
        ///     &quot;messages&quot;: [
        ///       { &quot;mimeType&quot;: &quot;multi_load/iframe&quot;, &quot;status&quot;: &quot;complete&quot;, &quot;content&quot;: &quot;Low hemoglobin is commonly seen in iron deficiency anemia, blood loss, or abnormal hematopoietic function. It is recommended to consult a doctor with the complete test report.&quot; }
        ///     ]
        ///   }
        /// }
        /// </c></pre>
        /// <para>SSE streaming response (only new snapshots are used to overwrite the same body text):</para>
        /// <pre><code class="language-text">data: {&quot;data&quot;:{&quot;messages&quot;:[{&quot;mimeType&quot;:&quot;multi_load/iframe&quot;,&quot;status&quot;:&quot;processing&quot;,&quot;content&quot;:&quot;Low hemoglobin is commonly seen in&quot;}]}}
        /// event: complete
        /// data: {&quot;data&quot;:{&quot;messages&quot;:[{&quot;mimeType&quot;:&quot;multi_load/iframe&quot;,&quot;status&quot;:&quot;complete&quot;,&quot;content&quot;:&quot;Low hemoglobin is commonly seen in conditions such as iron deficiency anemia.&quot;}]}}
        /// </c></pre>
        /// <para>Failed response (such as HTTP <c>400</c>):</para>
        /// <pre><code class="language-json">{
        ///   &quot;error&quot;: { &quot;code&quot;: &quot;INVALID_REQUEST_ERROR&quot;, &quot;message&quot;: &quot;params.modelName is required&quot;, &quot;requestId&quot;: &quot;med-model-001&quot; }
        /// }
        /// </c></pre>
        /// <h2>Conversation history, image-text content blocks, and streaming rules</h2>
        /// <list type="bullet">
        /// <item><description><b>System prompt (optional)</b>: Customizes the response style. You can pass at most one <c>system</c> message per request. It must be placed at the beginning of <c>data.messages</c> and only supports non-empty plain text, such as <c>{&quot;role&quot;:&quot;system&quot;,&quot;content&quot;:&quot;Please answer point by point in plain language.&quot;}</c>. This message is not counted in the history turns. To reuse it, pass it in every turn.</description></item>
        /// <item><description><b>Conversation history (<c>communication.historyOwner</c>)</b>: If set to <c>CLIENT</c>, the client submits the most recent N complete <c>user</c>/<c>assistant</c> Q&amp;A pairs in chronological order in <c>data.messages</c>, and appends the current <c>user</c> message. The current <c>user</c> message is not counted in the history turns, and <c>assistant</c> messages must be plain text only. The upper limit depends on the current application configuration, and the earliest complete Q&amp;A pair is removed if the limit is exceeded. If set to <c>GATEWAY</c>, except for the optional <c>system</c> message, only the current <c>user</c> message is passed. The server manages and selects the most recent history based on the configuration. To continue a conversation, keep <c>historyOwner</c> unchanged. Switching it returns <c>409</c>. Send requests for the same session serially.</description></item>
        /// <item><description><b>Streaming and audio</b>: The SSE body is usually a cumulative snapshot, and only new snapshots are used to overwrite the same body text. The displayed body text is retained when progress, card, audio, or empty end events are encountered. Do not use <c>messages[].status</c> to determine the end. You must process the <c>event: complete</c> data before ending. If <c>event: error</c> is received, treat it as a failure immediately.</description></item>
        /// <item><description><b>Image-text content blocks</b>: When image understanding is involved, you can change <c>data.messages[].content</c> to an array of content blocks. Images support HTTPS URLs accessible by the service or Base64 data URLs. <c>imageUrl</c> can be passed as a string or <c>{&quot;url&quot;: &quot;...&quot;}</c>:</description></item>
        /// </list>
        /// <pre><code class="language-json">[
        ///   { &quot;type&quot;: &quot;text&quot;, &quot;text&quot;: &quot;Please provide a brief explanation based on the lab report values.&quot; },
        ///   { &quot;type&quot;: &quot;image_url&quot;, &quot;imageUrl&quot;: { &quot;url&quot;: &quot;https://example.com/lab-result.png&quot; } }
        /// ]
        /// </c></pre>
        /// <h2>Error code reference</h2>
        /// <para>Determine business failures based on <c>error.code</c> instead of matching the text in <c>error.message</c>. For Alibaba Cloud POP faults, check <c>Code</c>, <c>Message</c>, and the <c>x-acs-request-id</c> response header.</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>HTTP status</th>
        /// <th>Error code</th>
        /// <th>Description and troubleshooting suggestions</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>400, 404, 413</td>
        /// <td><c>INVALID_REQUEST_ERROR</c></td>
        /// <td>Check the field types, <c>params.modelName</c> (do not pass <c>directAgent</c>), request ID, image encoding, and path. If the body or media is too large, reduce the size before committing.</td>
        /// </tr>
        /// <tr>
        /// <td>401</td>
        /// <td><c>AUTHENTICATION_ERROR</c></td>
        /// <td>Authentication fault. Check your Alibaba Cloud AccessKey ID/AccessKey Secret or STS credentials, request signature, UNIX timestamp, and nonce.</td>
        /// </tr>
        /// <tr>
        /// <td>403</td>
        /// <td><c>PERMISSION_ERROR</c></td>
        /// <td>Check the service activation status, <c>appId</c>, model authorization, and session ownership. Ensure that the account is not disabled.</td>
        /// </tr>
        /// <tr>
        /// <td>403</td>
        /// <td><c>INVALID_REQUEST_ERROR</c></td>
        /// <td>Check for missing or out-of-bounds parameters and content moderation results. Correct the issues before resending.</td>
        /// </tr>
        /// <tr>
        /// <td>409</td>
        /// <td><c>INVALID_REQUEST_ERROR</c></td>
        /// <td>Wait for the in-flight request of the same session to finish. Check <c>historyOwner</c> (cannot be switched) and duplicate commits.</td>
        /// </tr>
        /// <tr>
        /// <td>429</td>
        /// <td><c>QUOTA_EXCEED_ERROR</c></td>
        /// <td>Throttling or quota limit triggered. Reduce the rate or concurrent requests, or check your quota.</td>
        /// </tr>
        /// <tr>
        /// <td>429, 500, 504</td>
        /// <td><c>SERVER_ERROR</c></td>
        /// <td>The service is temporarily not active, processing failed, or a timeout occurred. Record <c>communication.requestId</c> and <c>x-acs-request-id</c>, confirm the status of the original request, rewind, and perform a backoff retry (if <c>Retry-After</c> is present, wait for the specified seconds).</td>
        /// </tr>
        /// </tbody></table>
        /// <h2>Appendix A: Model inference parameters (<c>params</c>)</h2>
        /// <para>Only <c>modelName</c> is required. Specify other parameters directly in <c>params</c> at the same level as <c>modelName</c>.</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th align="left">Parameter</th>
        /// <th align="left">Type</th>
        /// <th align="left">Description</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td align="left"><c>modelName</c></td>
        /// <td align="left">String</td>
        /// <td align="left"><b>Required</b>. Select one activated model for each request. For Plus, specify <c>med_qwen4-vl-125</c>. For Flash, specify <c>qwen3-vl-32-fec7xzpvec</c>. The model name is case-sensitive and cannot contain leading or trailing whitespace. Do not specify <c>params.directAgent</c>.</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>responseStreaming</c></td>
        /// <td align="left">Boolean</td>
        /// <td align="left">The response mode. <c>true</c> returns an SSE event stream, and <c>false</c> returns a complete JSON object. Explicit values take precedence. If omitted, you can select SSE by using the <c>Accept: text/event-stream</c> request header.</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>outputAudio</c></td>
        /// <td align="left">Boolean</td>
        /// <td align="left">Specifies whether to read the response aloud. Accounts with audio output activated can pass <c>true</c> to request audio. If <c>false</c> is passed or this parameter is omitted, no audio is returned.</td>
        /// </tr>
        /// </tbody></table>
        /// <h3>Optional generation parameters</h3>
        /// <para>The following parameters take effect only for the current request. Recommended values are provided for debugging reference. For the first four parameters, pass JSON numbers. The server ignores values with type errors or out-of-bounds values on an item-by-item basis. For <c>reasoningEffort</c>, pass a string.</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th align="left">Parameter</th>
        /// <th align="left">Server-side range</th>
        /// <th align="left">Recommended value</th>
        /// <th align="left">Meaning and tuning impact</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td align="left"><c>temperature</c></td>
        /// <td align="left">Finite number, ≥ 0</td>
        /// <td align="left"><c>0.1</c></td>
        /// <td align="left">Controls the randomness of sampling. A lower value favors high-probability candidates, but different responses may still be generated.</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>topP</c></td>
        /// <td align="left">(0, 1]</td>
        /// <td align="left"><c>0.9</c></td>
        /// <td align="left">Retains candidate tokens whose cumulative probability reaches the threshold, sorted by probability in descending order. Lowering the threshold narrows the candidate range.</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>repetitionPenalty</c></td>
        /// <td align="left">(0, 2]</td>
        /// <td align="left"><c>1.02</c></td>
        /// <td align="left">Adjusts the scores of appeared tokens proportionally. 1 means no penalty, and a value greater than 1 suppresses repetition. An excessively high value may affect the necessary reuse of medical terms.</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>presencePenalty</c></td>
        /// <td align="left">[-2, 2]</td>
        /// <td align="left"><c>0.0</c></td>
        /// <td align="left">Applies a fixed score adjustment to appeared tokens, which does not accumulate with the number of occurrences. A positive value encourages new content, a negative value encourages reuse, and 0 is neutral.</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>reasoningEffort</c></td>
        /// <td align="left"><c>low</c>, <c>medium</c>, <c>xhigh</c></td>
        /// <td align="left"><c>medium</c></td>
        /// <td align="left">Controls the thinking intensity, which may affect the time consumed and generation length. Takes effect only when thinking is enabled for Flash. Passing this parameter alone does not enable thinking. <c>high</c> is an invalid value and is ignored by the server.</td>
        /// </tr>
        /// </tbody></table>
        /// </description>
        /// 
        /// <param name="request">
        /// MedicalModelInferenceRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// MedicalModelInferenceResponse
        /// </returns>
        public MedicalModelInferenceResponse MedicalModelInferenceWithOptions(MedicalModelInferenceRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Communication))
            {
                body["communication"] = request.Communication;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Data))
            {
                body["data"] = request.Data;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Params))
            {
                body["params"] = request.Params;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "MedicalModelInference",
                Version = "2026-12-18",
                Protocol = "HTTPS",
                Pathname = "/v1/api/directModel",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<MedicalModelInferenceResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs inference using a specified medical model.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request instructions</h2>
        /// <list type="bullet">
        /// <item><description>Directly invokes the Qwen healthcare large language model for text or image-text inference by using Alibaba Cloud OpenAPI authentication. Before you call this API, you must activate the Qwen healthcare service by using <c>QwenB2BMed / OpenService</c>.</description></item>
        /// <item><description>In non-streaming mode (<c>responseStreaming: false</c>), a complete JSON object is returned. In streaming mode (<c>responseStreaming: true</c>), a Server-Sent Events (SSE) event stream is returned. For the types and usage of each field in <c>params</c>, see Appendix A.</description></item>
        /// </list>
        /// <h2>Model selection and parameter limits</h2>
        /// <list type="bullet">
        /// <item><description><b><c>params.modelName</c> is required</b>: Specify the full name of a model activated for your account. Do not include leading or trailing spaces. The list of available models depends on your activation status or service support. Example values are not guaranteed to be activated by default for all accounts. <b>Do not specify <c>params.directAgent</c> at the same time.</b></description></item>
        /// <item><description><b>Model differences and parameter boundaries</b>: Capabilities vary across models. For example, <c>med_qwen4-vl-125</c> returns text responses and ignores the deep thinking switch. Do not directly apply the sampling, agent, or extension parameters of <c>Chat</c> to this API. Capabilities such as <c>outputAudio</c> depend on the services activated for your account.</description></item>
        /// </list>
        /// <h2>Minimum request and standalone response examples</h2>
        /// <remarks>
        /// <para>Note: The automatic examples in the console summarize fields for various scenarios. Follow the examples below. When audio output is enabled, non-streaming responses may contain both <c>audioFrames</c> and a top-level <c>error</c>. For streaming responses, if an audio frame with <c>type=&quot;error&quot;</c> is received, treat the audio stream as failed.
        /// Minimum plain text inference request:</para>
        /// </remarks>
        /// <pre><code class="language-json">{
        ///   &quot;communication&quot;: { &quot;appId&quot;: &quot;my-app&quot;, &quot;requestId&quot;: &quot;med-model-001&quot;, &quot;sessionId&quot;: &quot;med-model-session-001&quot;, &quot;historyOwner&quot;: &quot;GATEWAY&quot; },
        ///   &quot;data&quot;: { &quot;messages&quot;: [{ &quot;role&quot;: &quot;user&quot;, &quot;content&quot;: &quot;What are the common causes of low hemoglobin in a complete blood count?&quot; }] },
        ///   &quot;params&quot;: { &quot;modelName&quot;: &quot;med_qwen4-vl-125&quot;, &quot;responseStreaming&quot;: false }
        /// }
        /// </c></pre>
        /// <para>Successful non-streaming response (HTTP <c>200</c>. For standard inference, focus only on the <c>content</c> in the body):</para>
        /// <pre><code class="language-json">{
        ///   &quot;communication&quot;: { &quot;requestId&quot;: &quot;med-model-001&quot;, &quot;sessionId&quot;: &quot;med-model-session-001&quot;, &quot;responseId&quot;: 0 },
        ///   &quot;data&quot;: {
        ///     &quot;messages&quot;: [
        ///       { &quot;mimeType&quot;: &quot;multi_load/iframe&quot;, &quot;status&quot;: &quot;complete&quot;, &quot;content&quot;: &quot;Low hemoglobin is commonly seen in iron deficiency anemia, blood loss, or abnormal hematopoietic function. It is recommended to consult a doctor with the complete test report.&quot; }
        ///     ]
        ///   }
        /// }
        /// </c></pre>
        /// <para>SSE streaming response (only new snapshots are used to overwrite the same body text):</para>
        /// <pre><code class="language-text">data: {&quot;data&quot;:{&quot;messages&quot;:[{&quot;mimeType&quot;:&quot;multi_load/iframe&quot;,&quot;status&quot;:&quot;processing&quot;,&quot;content&quot;:&quot;Low hemoglobin is commonly seen in&quot;}]}}
        /// event: complete
        /// data: {&quot;data&quot;:{&quot;messages&quot;:[{&quot;mimeType&quot;:&quot;multi_load/iframe&quot;,&quot;status&quot;:&quot;complete&quot;,&quot;content&quot;:&quot;Low hemoglobin is commonly seen in conditions such as iron deficiency anemia.&quot;}]}}
        /// </c></pre>
        /// <para>Failed response (such as HTTP <c>400</c>):</para>
        /// <pre><code class="language-json">{
        ///   &quot;error&quot;: { &quot;code&quot;: &quot;INVALID_REQUEST_ERROR&quot;, &quot;message&quot;: &quot;params.modelName is required&quot;, &quot;requestId&quot;: &quot;med-model-001&quot; }
        /// }
        /// </c></pre>
        /// <h2>Conversation history, image-text content blocks, and streaming rules</h2>
        /// <list type="bullet">
        /// <item><description><b>System prompt (optional)</b>: Customizes the response style. You can pass at most one <c>system</c> message per request. It must be placed at the beginning of <c>data.messages</c> and only supports non-empty plain text, such as <c>{&quot;role&quot;:&quot;system&quot;,&quot;content&quot;:&quot;Please answer point by point in plain language.&quot;}</c>. This message is not counted in the history turns. To reuse it, pass it in every turn.</description></item>
        /// <item><description><b>Conversation history (<c>communication.historyOwner</c>)</b>: If set to <c>CLIENT</c>, the client submits the most recent N complete <c>user</c>/<c>assistant</c> Q&amp;A pairs in chronological order in <c>data.messages</c>, and appends the current <c>user</c> message. The current <c>user</c> message is not counted in the history turns, and <c>assistant</c> messages must be plain text only. The upper limit depends on the current application configuration, and the earliest complete Q&amp;A pair is removed if the limit is exceeded. If set to <c>GATEWAY</c>, except for the optional <c>system</c> message, only the current <c>user</c> message is passed. The server manages and selects the most recent history based on the configuration. To continue a conversation, keep <c>historyOwner</c> unchanged. Switching it returns <c>409</c>. Send requests for the same session serially.</description></item>
        /// <item><description><b>Streaming and audio</b>: The SSE body is usually a cumulative snapshot, and only new snapshots are used to overwrite the same body text. The displayed body text is retained when progress, card, audio, or empty end events are encountered. Do not use <c>messages[].status</c> to determine the end. You must process the <c>event: complete</c> data before ending. If <c>event: error</c> is received, treat it as a failure immediately.</description></item>
        /// <item><description><b>Image-text content blocks</b>: When image understanding is involved, you can change <c>data.messages[].content</c> to an array of content blocks. Images support HTTPS URLs accessible by the service or Base64 data URLs. <c>imageUrl</c> can be passed as a string or <c>{&quot;url&quot;: &quot;...&quot;}</c>:</description></item>
        /// </list>
        /// <pre><code class="language-json">[
        ///   { &quot;type&quot;: &quot;text&quot;, &quot;text&quot;: &quot;Please provide a brief explanation based on the lab report values.&quot; },
        ///   { &quot;type&quot;: &quot;image_url&quot;, &quot;imageUrl&quot;: { &quot;url&quot;: &quot;https://example.com/lab-result.png&quot; } }
        /// ]
        /// </c></pre>
        /// <h2>Error code reference</h2>
        /// <para>Determine business failures based on <c>error.code</c> instead of matching the text in <c>error.message</c>. For Alibaba Cloud POP faults, check <c>Code</c>, <c>Message</c>, and the <c>x-acs-request-id</c> response header.</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>HTTP status</th>
        /// <th>Error code</th>
        /// <th>Description and troubleshooting suggestions</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>400, 404, 413</td>
        /// <td><c>INVALID_REQUEST_ERROR</c></td>
        /// <td>Check the field types, <c>params.modelName</c> (do not pass <c>directAgent</c>), request ID, image encoding, and path. If the body or media is too large, reduce the size before committing.</td>
        /// </tr>
        /// <tr>
        /// <td>401</td>
        /// <td><c>AUTHENTICATION_ERROR</c></td>
        /// <td>Authentication fault. Check your Alibaba Cloud AccessKey ID/AccessKey Secret or STS credentials, request signature, UNIX timestamp, and nonce.</td>
        /// </tr>
        /// <tr>
        /// <td>403</td>
        /// <td><c>PERMISSION_ERROR</c></td>
        /// <td>Check the service activation status, <c>appId</c>, model authorization, and session ownership. Ensure that the account is not disabled.</td>
        /// </tr>
        /// <tr>
        /// <td>403</td>
        /// <td><c>INVALID_REQUEST_ERROR</c></td>
        /// <td>Check for missing or out-of-bounds parameters and content moderation results. Correct the issues before resending.</td>
        /// </tr>
        /// <tr>
        /// <td>409</td>
        /// <td><c>INVALID_REQUEST_ERROR</c></td>
        /// <td>Wait for the in-flight request of the same session to finish. Check <c>historyOwner</c> (cannot be switched) and duplicate commits.</td>
        /// </tr>
        /// <tr>
        /// <td>429</td>
        /// <td><c>QUOTA_EXCEED_ERROR</c></td>
        /// <td>Throttling or quota limit triggered. Reduce the rate or concurrent requests, or check your quota.</td>
        /// </tr>
        /// <tr>
        /// <td>429, 500, 504</td>
        /// <td><c>SERVER_ERROR</c></td>
        /// <td>The service is temporarily not active, processing failed, or a timeout occurred. Record <c>communication.requestId</c> and <c>x-acs-request-id</c>, confirm the status of the original request, rewind, and perform a backoff retry (if <c>Retry-After</c> is present, wait for the specified seconds).</td>
        /// </tr>
        /// </tbody></table>
        /// <h2>Appendix A: Model inference parameters (<c>params</c>)</h2>
        /// <para>Only <c>modelName</c> is required. Specify other parameters directly in <c>params</c> at the same level as <c>modelName</c>.</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th align="left">Parameter</th>
        /// <th align="left">Type</th>
        /// <th align="left">Description</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td align="left"><c>modelName</c></td>
        /// <td align="left">String</td>
        /// <td align="left"><b>Required</b>. Select one activated model for each request. For Plus, specify <c>med_qwen4-vl-125</c>. For Flash, specify <c>qwen3-vl-32-fec7xzpvec</c>. The model name is case-sensitive and cannot contain leading or trailing whitespace. Do not specify <c>params.directAgent</c>.</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>responseStreaming</c></td>
        /// <td align="left">Boolean</td>
        /// <td align="left">The response mode. <c>true</c> returns an SSE event stream, and <c>false</c> returns a complete JSON object. Explicit values take precedence. If omitted, you can select SSE by using the <c>Accept: text/event-stream</c> request header.</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>outputAudio</c></td>
        /// <td align="left">Boolean</td>
        /// <td align="left">Specifies whether to read the response aloud. Accounts with audio output activated can pass <c>true</c> to request audio. If <c>false</c> is passed or this parameter is omitted, no audio is returned.</td>
        /// </tr>
        /// </tbody></table>
        /// <h3>Optional generation parameters</h3>
        /// <para>The following parameters take effect only for the current request. Recommended values are provided for debugging reference. For the first four parameters, pass JSON numbers. The server ignores values with type errors or out-of-bounds values on an item-by-item basis. For <c>reasoningEffort</c>, pass a string.</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th align="left">Parameter</th>
        /// <th align="left">Server-side range</th>
        /// <th align="left">Recommended value</th>
        /// <th align="left">Meaning and tuning impact</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td align="left"><c>temperature</c></td>
        /// <td align="left">Finite number, ≥ 0</td>
        /// <td align="left"><c>0.1</c></td>
        /// <td align="left">Controls the randomness of sampling. A lower value favors high-probability candidates, but different responses may still be generated.</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>topP</c></td>
        /// <td align="left">(0, 1]</td>
        /// <td align="left"><c>0.9</c></td>
        /// <td align="left">Retains candidate tokens whose cumulative probability reaches the threshold, sorted by probability in descending order. Lowering the threshold narrows the candidate range.</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>repetitionPenalty</c></td>
        /// <td align="left">(0, 2]</td>
        /// <td align="left"><c>1.02</c></td>
        /// <td align="left">Adjusts the scores of appeared tokens proportionally. 1 means no penalty, and a value greater than 1 suppresses repetition. An excessively high value may affect the necessary reuse of medical terms.</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>presencePenalty</c></td>
        /// <td align="left">[-2, 2]</td>
        /// <td align="left"><c>0.0</c></td>
        /// <td align="left">Applies a fixed score adjustment to appeared tokens, which does not accumulate with the number of occurrences. A positive value encourages new content, a negative value encourages reuse, and 0 is neutral.</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>reasoningEffort</c></td>
        /// <td align="left"><c>low</c>, <c>medium</c>, <c>xhigh</c></td>
        /// <td align="left"><c>medium</c></td>
        /// <td align="left">Controls the thinking intensity, which may affect the time consumed and generation length. Takes effect only when thinking is enabled for Flash. Passing this parameter alone does not enable thinking. <c>high</c> is an invalid value and is ignored by the server.</td>
        /// </tr>
        /// </tbody></table>
        /// </description>
        /// 
        /// <param name="request">
        /// MedicalModelInferenceRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// MedicalModelInferenceResponse
        /// </returns>
        public async Task<MedicalModelInferenceResponse> MedicalModelInferenceWithOptionsAsync(MedicalModelInferenceRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Communication))
            {
                body["communication"] = request.Communication;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Data))
            {
                body["data"] = request.Data;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Params))
            {
                body["params"] = request.Params;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "MedicalModelInference",
                Version = "2026-12-18",
                Protocol = "HTTPS",
                Pathname = "/v1/api/directModel",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<MedicalModelInferenceResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs inference using a specified medical model.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request instructions</h2>
        /// <list type="bullet">
        /// <item><description>Directly invokes the Qwen healthcare large language model for text or image-text inference by using Alibaba Cloud OpenAPI authentication. Before you call this API, you must activate the Qwen healthcare service by using <c>QwenB2BMed / OpenService</c>.</description></item>
        /// <item><description>In non-streaming mode (<c>responseStreaming: false</c>), a complete JSON object is returned. In streaming mode (<c>responseStreaming: true</c>), a Server-Sent Events (SSE) event stream is returned. For the types and usage of each field in <c>params</c>, see Appendix A.</description></item>
        /// </list>
        /// <h2>Model selection and parameter limits</h2>
        /// <list type="bullet">
        /// <item><description><b><c>params.modelName</c> is required</b>: Specify the full name of a model activated for your account. Do not include leading or trailing spaces. The list of available models depends on your activation status or service support. Example values are not guaranteed to be activated by default for all accounts. <b>Do not specify <c>params.directAgent</c> at the same time.</b></description></item>
        /// <item><description><b>Model differences and parameter boundaries</b>: Capabilities vary across models. For example, <c>med_qwen4-vl-125</c> returns text responses and ignores the deep thinking switch. Do not directly apply the sampling, agent, or extension parameters of <c>Chat</c> to this API. Capabilities such as <c>outputAudio</c> depend on the services activated for your account.</description></item>
        /// </list>
        /// <h2>Minimum request and standalone response examples</h2>
        /// <remarks>
        /// <para>Note: The automatic examples in the console summarize fields for various scenarios. Follow the examples below. When audio output is enabled, non-streaming responses may contain both <c>audioFrames</c> and a top-level <c>error</c>. For streaming responses, if an audio frame with <c>type=&quot;error&quot;</c> is received, treat the audio stream as failed.
        /// Minimum plain text inference request:</para>
        /// </remarks>
        /// <pre><code class="language-json">{
        ///   &quot;communication&quot;: { &quot;appId&quot;: &quot;my-app&quot;, &quot;requestId&quot;: &quot;med-model-001&quot;, &quot;sessionId&quot;: &quot;med-model-session-001&quot;, &quot;historyOwner&quot;: &quot;GATEWAY&quot; },
        ///   &quot;data&quot;: { &quot;messages&quot;: [{ &quot;role&quot;: &quot;user&quot;, &quot;content&quot;: &quot;What are the common causes of low hemoglobin in a complete blood count?&quot; }] },
        ///   &quot;params&quot;: { &quot;modelName&quot;: &quot;med_qwen4-vl-125&quot;, &quot;responseStreaming&quot;: false }
        /// }
        /// </c></pre>
        /// <para>Successful non-streaming response (HTTP <c>200</c>. For standard inference, focus only on the <c>content</c> in the body):</para>
        /// <pre><code class="language-json">{
        ///   &quot;communication&quot;: { &quot;requestId&quot;: &quot;med-model-001&quot;, &quot;sessionId&quot;: &quot;med-model-session-001&quot;, &quot;responseId&quot;: 0 },
        ///   &quot;data&quot;: {
        ///     &quot;messages&quot;: [
        ///       { &quot;mimeType&quot;: &quot;multi_load/iframe&quot;, &quot;status&quot;: &quot;complete&quot;, &quot;content&quot;: &quot;Low hemoglobin is commonly seen in iron deficiency anemia, blood loss, or abnormal hematopoietic function. It is recommended to consult a doctor with the complete test report.&quot; }
        ///     ]
        ///   }
        /// }
        /// </c></pre>
        /// <para>SSE streaming response (only new snapshots are used to overwrite the same body text):</para>
        /// <pre><code class="language-text">data: {&quot;data&quot;:{&quot;messages&quot;:[{&quot;mimeType&quot;:&quot;multi_load/iframe&quot;,&quot;status&quot;:&quot;processing&quot;,&quot;content&quot;:&quot;Low hemoglobin is commonly seen in&quot;}]}}
        /// event: complete
        /// data: {&quot;data&quot;:{&quot;messages&quot;:[{&quot;mimeType&quot;:&quot;multi_load/iframe&quot;,&quot;status&quot;:&quot;complete&quot;,&quot;content&quot;:&quot;Low hemoglobin is commonly seen in conditions such as iron deficiency anemia.&quot;}]}}
        /// </c></pre>
        /// <para>Failed response (such as HTTP <c>400</c>):</para>
        /// <pre><code class="language-json">{
        ///   &quot;error&quot;: { &quot;code&quot;: &quot;INVALID_REQUEST_ERROR&quot;, &quot;message&quot;: &quot;params.modelName is required&quot;, &quot;requestId&quot;: &quot;med-model-001&quot; }
        /// }
        /// </c></pre>
        /// <h2>Conversation history, image-text content blocks, and streaming rules</h2>
        /// <list type="bullet">
        /// <item><description><b>System prompt (optional)</b>: Customizes the response style. You can pass at most one <c>system</c> message per request. It must be placed at the beginning of <c>data.messages</c> and only supports non-empty plain text, such as <c>{&quot;role&quot;:&quot;system&quot;,&quot;content&quot;:&quot;Please answer point by point in plain language.&quot;}</c>. This message is not counted in the history turns. To reuse it, pass it in every turn.</description></item>
        /// <item><description><b>Conversation history (<c>communication.historyOwner</c>)</b>: If set to <c>CLIENT</c>, the client submits the most recent N complete <c>user</c>/<c>assistant</c> Q&amp;A pairs in chronological order in <c>data.messages</c>, and appends the current <c>user</c> message. The current <c>user</c> message is not counted in the history turns, and <c>assistant</c> messages must be plain text only. The upper limit depends on the current application configuration, and the earliest complete Q&amp;A pair is removed if the limit is exceeded. If set to <c>GATEWAY</c>, except for the optional <c>system</c> message, only the current <c>user</c> message is passed. The server manages and selects the most recent history based on the configuration. To continue a conversation, keep <c>historyOwner</c> unchanged. Switching it returns <c>409</c>. Send requests for the same session serially.</description></item>
        /// <item><description><b>Streaming and audio</b>: The SSE body is usually a cumulative snapshot, and only new snapshots are used to overwrite the same body text. The displayed body text is retained when progress, card, audio, or empty end events are encountered. Do not use <c>messages[].status</c> to determine the end. You must process the <c>event: complete</c> data before ending. If <c>event: error</c> is received, treat it as a failure immediately.</description></item>
        /// <item><description><b>Image-text content blocks</b>: When image understanding is involved, you can change <c>data.messages[].content</c> to an array of content blocks. Images support HTTPS URLs accessible by the service or Base64 data URLs. <c>imageUrl</c> can be passed as a string or <c>{&quot;url&quot;: &quot;...&quot;}</c>:</description></item>
        /// </list>
        /// <pre><code class="language-json">[
        ///   { &quot;type&quot;: &quot;text&quot;, &quot;text&quot;: &quot;Please provide a brief explanation based on the lab report values.&quot; },
        ///   { &quot;type&quot;: &quot;image_url&quot;, &quot;imageUrl&quot;: { &quot;url&quot;: &quot;https://example.com/lab-result.png&quot; } }
        /// ]
        /// </c></pre>
        /// <h2>Error code reference</h2>
        /// <para>Determine business failures based on <c>error.code</c> instead of matching the text in <c>error.message</c>. For Alibaba Cloud POP faults, check <c>Code</c>, <c>Message</c>, and the <c>x-acs-request-id</c> response header.</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>HTTP status</th>
        /// <th>Error code</th>
        /// <th>Description and troubleshooting suggestions</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>400, 404, 413</td>
        /// <td><c>INVALID_REQUEST_ERROR</c></td>
        /// <td>Check the field types, <c>params.modelName</c> (do not pass <c>directAgent</c>), request ID, image encoding, and path. If the body or media is too large, reduce the size before committing.</td>
        /// </tr>
        /// <tr>
        /// <td>401</td>
        /// <td><c>AUTHENTICATION_ERROR</c></td>
        /// <td>Authentication fault. Check your Alibaba Cloud AccessKey ID/AccessKey Secret or STS credentials, request signature, UNIX timestamp, and nonce.</td>
        /// </tr>
        /// <tr>
        /// <td>403</td>
        /// <td><c>PERMISSION_ERROR</c></td>
        /// <td>Check the service activation status, <c>appId</c>, model authorization, and session ownership. Ensure that the account is not disabled.</td>
        /// </tr>
        /// <tr>
        /// <td>403</td>
        /// <td><c>INVALID_REQUEST_ERROR</c></td>
        /// <td>Check for missing or out-of-bounds parameters and content moderation results. Correct the issues before resending.</td>
        /// </tr>
        /// <tr>
        /// <td>409</td>
        /// <td><c>INVALID_REQUEST_ERROR</c></td>
        /// <td>Wait for the in-flight request of the same session to finish. Check <c>historyOwner</c> (cannot be switched) and duplicate commits.</td>
        /// </tr>
        /// <tr>
        /// <td>429</td>
        /// <td><c>QUOTA_EXCEED_ERROR</c></td>
        /// <td>Throttling or quota limit triggered. Reduce the rate or concurrent requests, or check your quota.</td>
        /// </tr>
        /// <tr>
        /// <td>429, 500, 504</td>
        /// <td><c>SERVER_ERROR</c></td>
        /// <td>The service is temporarily not active, processing failed, or a timeout occurred. Record <c>communication.requestId</c> and <c>x-acs-request-id</c>, confirm the status of the original request, rewind, and perform a backoff retry (if <c>Retry-After</c> is present, wait for the specified seconds).</td>
        /// </tr>
        /// </tbody></table>
        /// <h2>Appendix A: Model inference parameters (<c>params</c>)</h2>
        /// <para>Only <c>modelName</c> is required. Specify other parameters directly in <c>params</c> at the same level as <c>modelName</c>.</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th align="left">Parameter</th>
        /// <th align="left">Type</th>
        /// <th align="left">Description</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td align="left"><c>modelName</c></td>
        /// <td align="left">String</td>
        /// <td align="left"><b>Required</b>. Select one activated model for each request. For Plus, specify <c>med_qwen4-vl-125</c>. For Flash, specify <c>qwen3-vl-32-fec7xzpvec</c>. The model name is case-sensitive and cannot contain leading or trailing whitespace. Do not specify <c>params.directAgent</c>.</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>responseStreaming</c></td>
        /// <td align="left">Boolean</td>
        /// <td align="left">The response mode. <c>true</c> returns an SSE event stream, and <c>false</c> returns a complete JSON object. Explicit values take precedence. If omitted, you can select SSE by using the <c>Accept: text/event-stream</c> request header.</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>outputAudio</c></td>
        /// <td align="left">Boolean</td>
        /// <td align="left">Specifies whether to read the response aloud. Accounts with audio output activated can pass <c>true</c> to request audio. If <c>false</c> is passed or this parameter is omitted, no audio is returned.</td>
        /// </tr>
        /// </tbody></table>
        /// <h3>Optional generation parameters</h3>
        /// <para>The following parameters take effect only for the current request. Recommended values are provided for debugging reference. For the first four parameters, pass JSON numbers. The server ignores values with type errors or out-of-bounds values on an item-by-item basis. For <c>reasoningEffort</c>, pass a string.</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th align="left">Parameter</th>
        /// <th align="left">Server-side range</th>
        /// <th align="left">Recommended value</th>
        /// <th align="left">Meaning and tuning impact</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td align="left"><c>temperature</c></td>
        /// <td align="left">Finite number, ≥ 0</td>
        /// <td align="left"><c>0.1</c></td>
        /// <td align="left">Controls the randomness of sampling. A lower value favors high-probability candidates, but different responses may still be generated.</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>topP</c></td>
        /// <td align="left">(0, 1]</td>
        /// <td align="left"><c>0.9</c></td>
        /// <td align="left">Retains candidate tokens whose cumulative probability reaches the threshold, sorted by probability in descending order. Lowering the threshold narrows the candidate range.</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>repetitionPenalty</c></td>
        /// <td align="left">(0, 2]</td>
        /// <td align="left"><c>1.02</c></td>
        /// <td align="left">Adjusts the scores of appeared tokens proportionally. 1 means no penalty, and a value greater than 1 suppresses repetition. An excessively high value may affect the necessary reuse of medical terms.</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>presencePenalty</c></td>
        /// <td align="left">[-2, 2]</td>
        /// <td align="left"><c>0.0</c></td>
        /// <td align="left">Applies a fixed score adjustment to appeared tokens, which does not accumulate with the number of occurrences. A positive value encourages new content, a negative value encourages reuse, and 0 is neutral.</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>reasoningEffort</c></td>
        /// <td align="left"><c>low</c>, <c>medium</c>, <c>xhigh</c></td>
        /// <td align="left"><c>medium</c></td>
        /// <td align="left">Controls the thinking intensity, which may affect the time consumed and generation length. Takes effect only when thinking is enabled for Flash. Passing this parameter alone does not enable thinking. <c>high</c> is an invalid value and is ignored by the server.</td>
        /// </tr>
        /// </tbody></table>
        /// </description>
        /// 
        /// <param name="request">
        /// MedicalModelInferenceRequest
        /// </param>
        /// 
        /// <returns>
        /// MedicalModelInferenceResponse
        /// </returns>
        public MedicalModelInferenceResponse MedicalModelInference(MedicalModelInferenceRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return MedicalModelInferenceWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs inference using a specified medical model.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request instructions</h2>
        /// <list type="bullet">
        /// <item><description>Directly invokes the Qwen healthcare large language model for text or image-text inference by using Alibaba Cloud OpenAPI authentication. Before you call this API, you must activate the Qwen healthcare service by using <c>QwenB2BMed / OpenService</c>.</description></item>
        /// <item><description>In non-streaming mode (<c>responseStreaming: false</c>), a complete JSON object is returned. In streaming mode (<c>responseStreaming: true</c>), a Server-Sent Events (SSE) event stream is returned. For the types and usage of each field in <c>params</c>, see Appendix A.</description></item>
        /// </list>
        /// <h2>Model selection and parameter limits</h2>
        /// <list type="bullet">
        /// <item><description><b><c>params.modelName</c> is required</b>: Specify the full name of a model activated for your account. Do not include leading or trailing spaces. The list of available models depends on your activation status or service support. Example values are not guaranteed to be activated by default for all accounts. <b>Do not specify <c>params.directAgent</c> at the same time.</b></description></item>
        /// <item><description><b>Model differences and parameter boundaries</b>: Capabilities vary across models. For example, <c>med_qwen4-vl-125</c> returns text responses and ignores the deep thinking switch. Do not directly apply the sampling, agent, or extension parameters of <c>Chat</c> to this API. Capabilities such as <c>outputAudio</c> depend on the services activated for your account.</description></item>
        /// </list>
        /// <h2>Minimum request and standalone response examples</h2>
        /// <remarks>
        /// <para>Note: The automatic examples in the console summarize fields for various scenarios. Follow the examples below. When audio output is enabled, non-streaming responses may contain both <c>audioFrames</c> and a top-level <c>error</c>. For streaming responses, if an audio frame with <c>type=&quot;error&quot;</c> is received, treat the audio stream as failed.
        /// Minimum plain text inference request:</para>
        /// </remarks>
        /// <pre><code class="language-json">{
        ///   &quot;communication&quot;: { &quot;appId&quot;: &quot;my-app&quot;, &quot;requestId&quot;: &quot;med-model-001&quot;, &quot;sessionId&quot;: &quot;med-model-session-001&quot;, &quot;historyOwner&quot;: &quot;GATEWAY&quot; },
        ///   &quot;data&quot;: { &quot;messages&quot;: [{ &quot;role&quot;: &quot;user&quot;, &quot;content&quot;: &quot;What are the common causes of low hemoglobin in a complete blood count?&quot; }] },
        ///   &quot;params&quot;: { &quot;modelName&quot;: &quot;med_qwen4-vl-125&quot;, &quot;responseStreaming&quot;: false }
        /// }
        /// </c></pre>
        /// <para>Successful non-streaming response (HTTP <c>200</c>. For standard inference, focus only on the <c>content</c> in the body):</para>
        /// <pre><code class="language-json">{
        ///   &quot;communication&quot;: { &quot;requestId&quot;: &quot;med-model-001&quot;, &quot;sessionId&quot;: &quot;med-model-session-001&quot;, &quot;responseId&quot;: 0 },
        ///   &quot;data&quot;: {
        ///     &quot;messages&quot;: [
        ///       { &quot;mimeType&quot;: &quot;multi_load/iframe&quot;, &quot;status&quot;: &quot;complete&quot;, &quot;content&quot;: &quot;Low hemoglobin is commonly seen in iron deficiency anemia, blood loss, or abnormal hematopoietic function. It is recommended to consult a doctor with the complete test report.&quot; }
        ///     ]
        ///   }
        /// }
        /// </c></pre>
        /// <para>SSE streaming response (only new snapshots are used to overwrite the same body text):</para>
        /// <pre><code class="language-text">data: {&quot;data&quot;:{&quot;messages&quot;:[{&quot;mimeType&quot;:&quot;multi_load/iframe&quot;,&quot;status&quot;:&quot;processing&quot;,&quot;content&quot;:&quot;Low hemoglobin is commonly seen in&quot;}]}}
        /// event: complete
        /// data: {&quot;data&quot;:{&quot;messages&quot;:[{&quot;mimeType&quot;:&quot;multi_load/iframe&quot;,&quot;status&quot;:&quot;complete&quot;,&quot;content&quot;:&quot;Low hemoglobin is commonly seen in conditions such as iron deficiency anemia.&quot;}]}}
        /// </c></pre>
        /// <para>Failed response (such as HTTP <c>400</c>):</para>
        /// <pre><code class="language-json">{
        ///   &quot;error&quot;: { &quot;code&quot;: &quot;INVALID_REQUEST_ERROR&quot;, &quot;message&quot;: &quot;params.modelName is required&quot;, &quot;requestId&quot;: &quot;med-model-001&quot; }
        /// }
        /// </c></pre>
        /// <h2>Conversation history, image-text content blocks, and streaming rules</h2>
        /// <list type="bullet">
        /// <item><description><b>System prompt (optional)</b>: Customizes the response style. You can pass at most one <c>system</c> message per request. It must be placed at the beginning of <c>data.messages</c> and only supports non-empty plain text, such as <c>{&quot;role&quot;:&quot;system&quot;,&quot;content&quot;:&quot;Please answer point by point in plain language.&quot;}</c>. This message is not counted in the history turns. To reuse it, pass it in every turn.</description></item>
        /// <item><description><b>Conversation history (<c>communication.historyOwner</c>)</b>: If set to <c>CLIENT</c>, the client submits the most recent N complete <c>user</c>/<c>assistant</c> Q&amp;A pairs in chronological order in <c>data.messages</c>, and appends the current <c>user</c> message. The current <c>user</c> message is not counted in the history turns, and <c>assistant</c> messages must be plain text only. The upper limit depends on the current application configuration, and the earliest complete Q&amp;A pair is removed if the limit is exceeded. If set to <c>GATEWAY</c>, except for the optional <c>system</c> message, only the current <c>user</c> message is passed. The server manages and selects the most recent history based on the configuration. To continue a conversation, keep <c>historyOwner</c> unchanged. Switching it returns <c>409</c>. Send requests for the same session serially.</description></item>
        /// <item><description><b>Streaming and audio</b>: The SSE body is usually a cumulative snapshot, and only new snapshots are used to overwrite the same body text. The displayed body text is retained when progress, card, audio, or empty end events are encountered. Do not use <c>messages[].status</c> to determine the end. You must process the <c>event: complete</c> data before ending. If <c>event: error</c> is received, treat it as a failure immediately.</description></item>
        /// <item><description><b>Image-text content blocks</b>: When image understanding is involved, you can change <c>data.messages[].content</c> to an array of content blocks. Images support HTTPS URLs accessible by the service or Base64 data URLs. <c>imageUrl</c> can be passed as a string or <c>{&quot;url&quot;: &quot;...&quot;}</c>:</description></item>
        /// </list>
        /// <pre><code class="language-json">[
        ///   { &quot;type&quot;: &quot;text&quot;, &quot;text&quot;: &quot;Please provide a brief explanation based on the lab report values.&quot; },
        ///   { &quot;type&quot;: &quot;image_url&quot;, &quot;imageUrl&quot;: { &quot;url&quot;: &quot;https://example.com/lab-result.png&quot; } }
        /// ]
        /// </c></pre>
        /// <h2>Error code reference</h2>
        /// <para>Determine business failures based on <c>error.code</c> instead of matching the text in <c>error.message</c>. For Alibaba Cloud POP faults, check <c>Code</c>, <c>Message</c>, and the <c>x-acs-request-id</c> response header.</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>HTTP status</th>
        /// <th>Error code</th>
        /// <th>Description and troubleshooting suggestions</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>400, 404, 413</td>
        /// <td><c>INVALID_REQUEST_ERROR</c></td>
        /// <td>Check the field types, <c>params.modelName</c> (do not pass <c>directAgent</c>), request ID, image encoding, and path. If the body or media is too large, reduce the size before committing.</td>
        /// </tr>
        /// <tr>
        /// <td>401</td>
        /// <td><c>AUTHENTICATION_ERROR</c></td>
        /// <td>Authentication fault. Check your Alibaba Cloud AccessKey ID/AccessKey Secret or STS credentials, request signature, UNIX timestamp, and nonce.</td>
        /// </tr>
        /// <tr>
        /// <td>403</td>
        /// <td><c>PERMISSION_ERROR</c></td>
        /// <td>Check the service activation status, <c>appId</c>, model authorization, and session ownership. Ensure that the account is not disabled.</td>
        /// </tr>
        /// <tr>
        /// <td>403</td>
        /// <td><c>INVALID_REQUEST_ERROR</c></td>
        /// <td>Check for missing or out-of-bounds parameters and content moderation results. Correct the issues before resending.</td>
        /// </tr>
        /// <tr>
        /// <td>409</td>
        /// <td><c>INVALID_REQUEST_ERROR</c></td>
        /// <td>Wait for the in-flight request of the same session to finish. Check <c>historyOwner</c> (cannot be switched) and duplicate commits.</td>
        /// </tr>
        /// <tr>
        /// <td>429</td>
        /// <td><c>QUOTA_EXCEED_ERROR</c></td>
        /// <td>Throttling or quota limit triggered. Reduce the rate or concurrent requests, or check your quota.</td>
        /// </tr>
        /// <tr>
        /// <td>429, 500, 504</td>
        /// <td><c>SERVER_ERROR</c></td>
        /// <td>The service is temporarily not active, processing failed, or a timeout occurred. Record <c>communication.requestId</c> and <c>x-acs-request-id</c>, confirm the status of the original request, rewind, and perform a backoff retry (if <c>Retry-After</c> is present, wait for the specified seconds).</td>
        /// </tr>
        /// </tbody></table>
        /// <h2>Appendix A: Model inference parameters (<c>params</c>)</h2>
        /// <para>Only <c>modelName</c> is required. Specify other parameters directly in <c>params</c> at the same level as <c>modelName</c>.</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th align="left">Parameter</th>
        /// <th align="left">Type</th>
        /// <th align="left">Description</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td align="left"><c>modelName</c></td>
        /// <td align="left">String</td>
        /// <td align="left"><b>Required</b>. Select one activated model for each request. For Plus, specify <c>med_qwen4-vl-125</c>. For Flash, specify <c>qwen3-vl-32-fec7xzpvec</c>. The model name is case-sensitive and cannot contain leading or trailing whitespace. Do not specify <c>params.directAgent</c>.</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>responseStreaming</c></td>
        /// <td align="left">Boolean</td>
        /// <td align="left">The response mode. <c>true</c> returns an SSE event stream, and <c>false</c> returns a complete JSON object. Explicit values take precedence. If omitted, you can select SSE by using the <c>Accept: text/event-stream</c> request header.</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>outputAudio</c></td>
        /// <td align="left">Boolean</td>
        /// <td align="left">Specifies whether to read the response aloud. Accounts with audio output activated can pass <c>true</c> to request audio. If <c>false</c> is passed or this parameter is omitted, no audio is returned.</td>
        /// </tr>
        /// </tbody></table>
        /// <h3>Optional generation parameters</h3>
        /// <para>The following parameters take effect only for the current request. Recommended values are provided for debugging reference. For the first four parameters, pass JSON numbers. The server ignores values with type errors or out-of-bounds values on an item-by-item basis. For <c>reasoningEffort</c>, pass a string.</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th align="left">Parameter</th>
        /// <th align="left">Server-side range</th>
        /// <th align="left">Recommended value</th>
        /// <th align="left">Meaning and tuning impact</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td align="left"><c>temperature</c></td>
        /// <td align="left">Finite number, ≥ 0</td>
        /// <td align="left"><c>0.1</c></td>
        /// <td align="left">Controls the randomness of sampling. A lower value favors high-probability candidates, but different responses may still be generated.</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>topP</c></td>
        /// <td align="left">(0, 1]</td>
        /// <td align="left"><c>0.9</c></td>
        /// <td align="left">Retains candidate tokens whose cumulative probability reaches the threshold, sorted by probability in descending order. Lowering the threshold narrows the candidate range.</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>repetitionPenalty</c></td>
        /// <td align="left">(0, 2]</td>
        /// <td align="left"><c>1.02</c></td>
        /// <td align="left">Adjusts the scores of appeared tokens proportionally. 1 means no penalty, and a value greater than 1 suppresses repetition. An excessively high value may affect the necessary reuse of medical terms.</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>presencePenalty</c></td>
        /// <td align="left">[-2, 2]</td>
        /// <td align="left"><c>0.0</c></td>
        /// <td align="left">Applies a fixed score adjustment to appeared tokens, which does not accumulate with the number of occurrences. A positive value encourages new content, a negative value encourages reuse, and 0 is neutral.</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>reasoningEffort</c></td>
        /// <td align="left"><c>low</c>, <c>medium</c>, <c>xhigh</c></td>
        /// <td align="left"><c>medium</c></td>
        /// <td align="left">Controls the thinking intensity, which may affect the time consumed and generation length. Takes effect only when thinking is enabled for Flash. Passing this parameter alone does not enable thinking. <c>high</c> is an invalid value and is ignored by the server.</td>
        /// </tr>
        /// </tbody></table>
        /// </description>
        /// 
        /// <param name="request">
        /// MedicalModelInferenceRequest
        /// </param>
        /// 
        /// <returns>
        /// MedicalModelInferenceResponse
        /// </returns>
        public async Task<MedicalModelInferenceResponse> MedicalModelInferenceAsync(MedicalModelInferenceRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await MedicalModelInferenceWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits an activation request for the Qwen Health service for the current Alibaba Cloud account.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Usage notes</h2>
        /// <list type="bullet">
        /// <item><description>This API operation is used to apply for the activation of Qwen Health service for the current Alibaba Cloud account (<b>activated independently from the Internet-connected agent service</b>).</description></item>
        /// <item><description>Only Alibaba Cloud OpenAPI authentication (<c>qwenb2bmed:OpenService</c>) is required. It supports calls from the Alibaba Cloud account or authorized RAM users (<b>STS temporary roles are not supported</b>). The current version does not return additional service keys.</description></item>
        /// <item><description>The request body can be left empty or set to <c>{}</c> (when passing <c>{}</c>, include <c>Content-Type: application/json</c>). Do not include query parameters or extra fields. <b>Calling this API operation submits an activation application</b>.</description></item>
        /// <item><description>After activation takes effect: Call <c>MedicalAgentChat</c> for medical Q&amp;A or single-turn PDF health check report interpretation, and call <c>MedicalModelInference</c> to directly invoke authorized medical large language models.</description></item>
        /// </list>
        /// <h2>Response status, progress check, and independent response examples</h2>
        /// <remarks>
        /// <para>Note: Handle responses according to the following scenario examples. <c>orderId</c> and <c>spInstanceId</c> may be omitted depending on the status (<c>OPENING</c> does not necessarily include <c>spInstanceId</c>, and <c>ALREADY_OPENED</c> may only return <c>status</c>).</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Status value</th>
        /// <th>Description and what to do next</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td><c>OPENING</c></td>
        /// <td>The activation application has been accepted and is being processed. The health product does not have an independent entitlement query API operation. After an acceptance record is generated, you can invoke this API operation again at intervals to check the progress (returns the original order if still processing, and returns <c>ALREADY_OPENED</c> after taking effect. Do not treat this as a side-effect-free query, and do not invoke the Internet-connected version <c>ManageAgentEntitlements</c>).</td>
        /// </tr>
        /// <tr>
        /// <td><c>ACTIVE</c></td>
        /// <td>The service is activated and takes effect.</td>
        /// </tr>
        /// <tr>
        /// <td><c>ALREADY_OPENED</c></td>
        /// <td>The current account has already completed the activation. No need to apply again.</td>
        /// </tr>
        /// <tr>
        /// <td><c>ORDER_UNKNOWN</c></td>
        /// <td>The order status is temporarily unknown. Verify the order or contact service support. Do not commit repeatedly in succession.</td>
        /// </tr>
        /// <tr>
        /// <td><c>REJECTED</c></td>
        /// <td>The activation application was not approved. Verify the account qualifications or contact service support.</td>
        /// </tr>
        /// <tr>
        /// <td>Accepted response (HTTP <c>200</c>):</td>
        /// <td></td>
        /// </tr>
        /// </tbody></table>
        /// </remarks>
        /// <pre><code class="language-json">{&quot;status&quot;:&quot;OPENING&quot;,&quot;orderId&quot;:&quot;2000000000000001&quot;}
        /// </c></pre>
        /// <para>Activated response (HTTP <c>200</c>):</para>
        /// <pre><code class="language-json">{&quot;status&quot;:&quot;ALREADY_OPENED&quot;}
        /// </c></pre>
        /// <para>Failed response (such as HTTP <c>400</c>. The associate ID field in the fault body is <c>error.request_id</c>. Judge by <c>error.code</c>. <c>message</c> is for illustration only):</para>
        /// <pre><code class="language-json">{&quot;error&quot;:{&quot;code&quot;:&quot;INVALID_REQUEST&quot;,&quot;message&quot;:&quot;service activation failed&quot;,&quot;request_id&quot;:&quot;open-med-001&quot;}}
        /// </c></pre>
        /// <h2>Error codes</h2>
        /// <para>For business failures, read <c>error.code</c> and <c>error.message</c>. For troubleshooting, keep <c>error.request_id</c> and the response header <c>x-acs-request-id</c>.</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>HTTP status</th>
        /// <th>Error code</th>
        /// <th>Description and handling suggestions</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>400</td>
        /// <td><c>INVALID_REQUEST</c></td>
        /// <td>Keep the request body empty or <c>{}</c>. Do not pass extra fields, query parameters, or invalid JSON.</td>
        /// </tr>
        /// <tr>
        /// <td>403</td>
        /// <td><c>NANTIANMEN_ACCOUNT_UNVERIFIED</c></td>
        /// <td>Account identity verification failed. Use the Alibaba Cloud account or an authorized RAM user (<b>STS temporary roles are not supported</b>), and ensure that you have the <c>qwenb2bmed:OpenService</c> permission.</td>
        /// </tr>
        /// <tr>
        /// <td>409</td>
        /// <td><c>NANTIANMEN_ACCOUNT_ALREADY_BOUND</c></td>
        /// <td>The current account already has an associated activation record. Contact service support for verification.</td>
        /// </tr>
        /// <tr>
        /// <td>409</td>
        /// <td><c>NANTIANMEN_ORDER_OWNERSHIP_CONFLICT</c></td>
        /// <td>The order conflicts with the ownership of the current account. Provide the order ID and <c>x-acs-request-id</c> to contact service support.</td>
        /// </tr>
        /// <tr>
        /// <td>409</td>
        /// <td><c>NANTIANMEN_ORDER_MISMATCH</c></td>
        /// <td>The order information does not match. Keep the request ID and order ID to contact service support.</td>
        /// </tr>
        /// <tr>
        /// <td>413</td>
        /// <td><c>PAYLOAD_TOO_LARGE</c></td>
        /// <td>The request body exceeds the size limit. Send an empty body or <c>{}</c>.</td>
        /// </tr>
        /// <tr>
        /// <td>415</td>
        /// <td><c>UNSUPPORTED_MEDIA_TYPE</c></td>
        /// <td><c>Content-Type</c> must be <c>application/json</c>.</td>
        /// </tr>
        /// <tr>
        /// <td>503</td>
        /// <td><c>NANTIANMEN_ORDER_UNAVAILABLE</c></td>
        /// <td>The order status cannot be confirmed temporarily. Check again later. Do not submit applications repeatedly in succession.</td>
        /// </tr>
        /// <tr>
        /// <td>503</td>
        /// <td><c>NANTIANMEN_OPEN_UNAVAILABLE</c></td>
        /// <td>The activation service is temporarily unavailable or busy with concurrent requests. Try again later.</td>
        /// </tr>
        /// </tbody></table>
        /// </description>
        /// 
        /// <param name="request">
        /// OpenServiceRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OpenServiceResponse
        /// </returns>
        public OpenServiceResponse OpenServiceWithOptions(OpenServiceRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OpenService",
                Version = "2026-12-18",
                Protocol = "HTTPS",
                Pathname = "/v1/api/medical/openService",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<OpenServiceResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits an activation request for the Qwen Health service for the current Alibaba Cloud account.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Usage notes</h2>
        /// <list type="bullet">
        /// <item><description>This API operation is used to apply for the activation of Qwen Health service for the current Alibaba Cloud account (<b>activated independently from the Internet-connected agent service</b>).</description></item>
        /// <item><description>Only Alibaba Cloud OpenAPI authentication (<c>qwenb2bmed:OpenService</c>) is required. It supports calls from the Alibaba Cloud account or authorized RAM users (<b>STS temporary roles are not supported</b>). The current version does not return additional service keys.</description></item>
        /// <item><description>The request body can be left empty or set to <c>{}</c> (when passing <c>{}</c>, include <c>Content-Type: application/json</c>). Do not include query parameters or extra fields. <b>Calling this API operation submits an activation application</b>.</description></item>
        /// <item><description>After activation takes effect: Call <c>MedicalAgentChat</c> for medical Q&amp;A or single-turn PDF health check report interpretation, and call <c>MedicalModelInference</c> to directly invoke authorized medical large language models.</description></item>
        /// </list>
        /// <h2>Response status, progress check, and independent response examples</h2>
        /// <remarks>
        /// <para>Note: Handle responses according to the following scenario examples. <c>orderId</c> and <c>spInstanceId</c> may be omitted depending on the status (<c>OPENING</c> does not necessarily include <c>spInstanceId</c>, and <c>ALREADY_OPENED</c> may only return <c>status</c>).</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Status value</th>
        /// <th>Description and what to do next</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td><c>OPENING</c></td>
        /// <td>The activation application has been accepted and is being processed. The health product does not have an independent entitlement query API operation. After an acceptance record is generated, you can invoke this API operation again at intervals to check the progress (returns the original order if still processing, and returns <c>ALREADY_OPENED</c> after taking effect. Do not treat this as a side-effect-free query, and do not invoke the Internet-connected version <c>ManageAgentEntitlements</c>).</td>
        /// </tr>
        /// <tr>
        /// <td><c>ACTIVE</c></td>
        /// <td>The service is activated and takes effect.</td>
        /// </tr>
        /// <tr>
        /// <td><c>ALREADY_OPENED</c></td>
        /// <td>The current account has already completed the activation. No need to apply again.</td>
        /// </tr>
        /// <tr>
        /// <td><c>ORDER_UNKNOWN</c></td>
        /// <td>The order status is temporarily unknown. Verify the order or contact service support. Do not commit repeatedly in succession.</td>
        /// </tr>
        /// <tr>
        /// <td><c>REJECTED</c></td>
        /// <td>The activation application was not approved. Verify the account qualifications or contact service support.</td>
        /// </tr>
        /// <tr>
        /// <td>Accepted response (HTTP <c>200</c>):</td>
        /// <td></td>
        /// </tr>
        /// </tbody></table>
        /// </remarks>
        /// <pre><code class="language-json">{&quot;status&quot;:&quot;OPENING&quot;,&quot;orderId&quot;:&quot;2000000000000001&quot;}
        /// </c></pre>
        /// <para>Activated response (HTTP <c>200</c>):</para>
        /// <pre><code class="language-json">{&quot;status&quot;:&quot;ALREADY_OPENED&quot;}
        /// </c></pre>
        /// <para>Failed response (such as HTTP <c>400</c>. The associate ID field in the fault body is <c>error.request_id</c>. Judge by <c>error.code</c>. <c>message</c> is for illustration only):</para>
        /// <pre><code class="language-json">{&quot;error&quot;:{&quot;code&quot;:&quot;INVALID_REQUEST&quot;,&quot;message&quot;:&quot;service activation failed&quot;,&quot;request_id&quot;:&quot;open-med-001&quot;}}
        /// </c></pre>
        /// <h2>Error codes</h2>
        /// <para>For business failures, read <c>error.code</c> and <c>error.message</c>. For troubleshooting, keep <c>error.request_id</c> and the response header <c>x-acs-request-id</c>.</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>HTTP status</th>
        /// <th>Error code</th>
        /// <th>Description and handling suggestions</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>400</td>
        /// <td><c>INVALID_REQUEST</c></td>
        /// <td>Keep the request body empty or <c>{}</c>. Do not pass extra fields, query parameters, or invalid JSON.</td>
        /// </tr>
        /// <tr>
        /// <td>403</td>
        /// <td><c>NANTIANMEN_ACCOUNT_UNVERIFIED</c></td>
        /// <td>Account identity verification failed. Use the Alibaba Cloud account or an authorized RAM user (<b>STS temporary roles are not supported</b>), and ensure that you have the <c>qwenb2bmed:OpenService</c> permission.</td>
        /// </tr>
        /// <tr>
        /// <td>409</td>
        /// <td><c>NANTIANMEN_ACCOUNT_ALREADY_BOUND</c></td>
        /// <td>The current account already has an associated activation record. Contact service support for verification.</td>
        /// </tr>
        /// <tr>
        /// <td>409</td>
        /// <td><c>NANTIANMEN_ORDER_OWNERSHIP_CONFLICT</c></td>
        /// <td>The order conflicts with the ownership of the current account. Provide the order ID and <c>x-acs-request-id</c> to contact service support.</td>
        /// </tr>
        /// <tr>
        /// <td>409</td>
        /// <td><c>NANTIANMEN_ORDER_MISMATCH</c></td>
        /// <td>The order information does not match. Keep the request ID and order ID to contact service support.</td>
        /// </tr>
        /// <tr>
        /// <td>413</td>
        /// <td><c>PAYLOAD_TOO_LARGE</c></td>
        /// <td>The request body exceeds the size limit. Send an empty body or <c>{}</c>.</td>
        /// </tr>
        /// <tr>
        /// <td>415</td>
        /// <td><c>UNSUPPORTED_MEDIA_TYPE</c></td>
        /// <td><c>Content-Type</c> must be <c>application/json</c>.</td>
        /// </tr>
        /// <tr>
        /// <td>503</td>
        /// <td><c>NANTIANMEN_ORDER_UNAVAILABLE</c></td>
        /// <td>The order status cannot be confirmed temporarily. Check again later. Do not submit applications repeatedly in succession.</td>
        /// </tr>
        /// <tr>
        /// <td>503</td>
        /// <td><c>NANTIANMEN_OPEN_UNAVAILABLE</c></td>
        /// <td>The activation service is temporarily unavailable or busy with concurrent requests. Try again later.</td>
        /// </tr>
        /// </tbody></table>
        /// </description>
        /// 
        /// <param name="request">
        /// OpenServiceRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OpenServiceResponse
        /// </returns>
        public async Task<OpenServiceResponse> OpenServiceWithOptionsAsync(OpenServiceRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OpenService",
                Version = "2026-12-18",
                Protocol = "HTTPS",
                Pathname = "/v1/api/medical/openService",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<OpenServiceResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits an activation request for the Qwen Health service for the current Alibaba Cloud account.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Usage notes</h2>
        /// <list type="bullet">
        /// <item><description>This API operation is used to apply for the activation of Qwen Health service for the current Alibaba Cloud account (<b>activated independently from the Internet-connected agent service</b>).</description></item>
        /// <item><description>Only Alibaba Cloud OpenAPI authentication (<c>qwenb2bmed:OpenService</c>) is required. It supports calls from the Alibaba Cloud account or authorized RAM users (<b>STS temporary roles are not supported</b>). The current version does not return additional service keys.</description></item>
        /// <item><description>The request body can be left empty or set to <c>{}</c> (when passing <c>{}</c>, include <c>Content-Type: application/json</c>). Do not include query parameters or extra fields. <b>Calling this API operation submits an activation application</b>.</description></item>
        /// <item><description>After activation takes effect: Call <c>MedicalAgentChat</c> for medical Q&amp;A or single-turn PDF health check report interpretation, and call <c>MedicalModelInference</c> to directly invoke authorized medical large language models.</description></item>
        /// </list>
        /// <h2>Response status, progress check, and independent response examples</h2>
        /// <remarks>
        /// <para>Note: Handle responses according to the following scenario examples. <c>orderId</c> and <c>spInstanceId</c> may be omitted depending on the status (<c>OPENING</c> does not necessarily include <c>spInstanceId</c>, and <c>ALREADY_OPENED</c> may only return <c>status</c>).</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Status value</th>
        /// <th>Description and what to do next</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td><c>OPENING</c></td>
        /// <td>The activation application has been accepted and is being processed. The health product does not have an independent entitlement query API operation. After an acceptance record is generated, you can invoke this API operation again at intervals to check the progress (returns the original order if still processing, and returns <c>ALREADY_OPENED</c> after taking effect. Do not treat this as a side-effect-free query, and do not invoke the Internet-connected version <c>ManageAgentEntitlements</c>).</td>
        /// </tr>
        /// <tr>
        /// <td><c>ACTIVE</c></td>
        /// <td>The service is activated and takes effect.</td>
        /// </tr>
        /// <tr>
        /// <td><c>ALREADY_OPENED</c></td>
        /// <td>The current account has already completed the activation. No need to apply again.</td>
        /// </tr>
        /// <tr>
        /// <td><c>ORDER_UNKNOWN</c></td>
        /// <td>The order status is temporarily unknown. Verify the order or contact service support. Do not commit repeatedly in succession.</td>
        /// </tr>
        /// <tr>
        /// <td><c>REJECTED</c></td>
        /// <td>The activation application was not approved. Verify the account qualifications or contact service support.</td>
        /// </tr>
        /// <tr>
        /// <td>Accepted response (HTTP <c>200</c>):</td>
        /// <td></td>
        /// </tr>
        /// </tbody></table>
        /// </remarks>
        /// <pre><code class="language-json">{&quot;status&quot;:&quot;OPENING&quot;,&quot;orderId&quot;:&quot;2000000000000001&quot;}
        /// </c></pre>
        /// <para>Activated response (HTTP <c>200</c>):</para>
        /// <pre><code class="language-json">{&quot;status&quot;:&quot;ALREADY_OPENED&quot;}
        /// </c></pre>
        /// <para>Failed response (such as HTTP <c>400</c>. The associate ID field in the fault body is <c>error.request_id</c>. Judge by <c>error.code</c>. <c>message</c> is for illustration only):</para>
        /// <pre><code class="language-json">{&quot;error&quot;:{&quot;code&quot;:&quot;INVALID_REQUEST&quot;,&quot;message&quot;:&quot;service activation failed&quot;,&quot;request_id&quot;:&quot;open-med-001&quot;}}
        /// </c></pre>
        /// <h2>Error codes</h2>
        /// <para>For business failures, read <c>error.code</c> and <c>error.message</c>. For troubleshooting, keep <c>error.request_id</c> and the response header <c>x-acs-request-id</c>.</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>HTTP status</th>
        /// <th>Error code</th>
        /// <th>Description and handling suggestions</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>400</td>
        /// <td><c>INVALID_REQUEST</c></td>
        /// <td>Keep the request body empty or <c>{}</c>. Do not pass extra fields, query parameters, or invalid JSON.</td>
        /// </tr>
        /// <tr>
        /// <td>403</td>
        /// <td><c>NANTIANMEN_ACCOUNT_UNVERIFIED</c></td>
        /// <td>Account identity verification failed. Use the Alibaba Cloud account or an authorized RAM user (<b>STS temporary roles are not supported</b>), and ensure that you have the <c>qwenb2bmed:OpenService</c> permission.</td>
        /// </tr>
        /// <tr>
        /// <td>409</td>
        /// <td><c>NANTIANMEN_ACCOUNT_ALREADY_BOUND</c></td>
        /// <td>The current account already has an associated activation record. Contact service support for verification.</td>
        /// </tr>
        /// <tr>
        /// <td>409</td>
        /// <td><c>NANTIANMEN_ORDER_OWNERSHIP_CONFLICT</c></td>
        /// <td>The order conflicts with the ownership of the current account. Provide the order ID and <c>x-acs-request-id</c> to contact service support.</td>
        /// </tr>
        /// <tr>
        /// <td>409</td>
        /// <td><c>NANTIANMEN_ORDER_MISMATCH</c></td>
        /// <td>The order information does not match. Keep the request ID and order ID to contact service support.</td>
        /// </tr>
        /// <tr>
        /// <td>413</td>
        /// <td><c>PAYLOAD_TOO_LARGE</c></td>
        /// <td>The request body exceeds the size limit. Send an empty body or <c>{}</c>.</td>
        /// </tr>
        /// <tr>
        /// <td>415</td>
        /// <td><c>UNSUPPORTED_MEDIA_TYPE</c></td>
        /// <td><c>Content-Type</c> must be <c>application/json</c>.</td>
        /// </tr>
        /// <tr>
        /// <td>503</td>
        /// <td><c>NANTIANMEN_ORDER_UNAVAILABLE</c></td>
        /// <td>The order status cannot be confirmed temporarily. Check again later. Do not submit applications repeatedly in succession.</td>
        /// </tr>
        /// <tr>
        /// <td>503</td>
        /// <td><c>NANTIANMEN_OPEN_UNAVAILABLE</c></td>
        /// <td>The activation service is temporarily unavailable or busy with concurrent requests. Try again later.</td>
        /// </tr>
        /// </tbody></table>
        /// </description>
        /// 
        /// <param name="request">
        /// OpenServiceRequest
        /// </param>
        /// 
        /// <returns>
        /// OpenServiceResponse
        /// </returns>
        public OpenServiceResponse OpenService(OpenServiceRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return OpenServiceWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits an activation request for the Qwen Health service for the current Alibaba Cloud account.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Usage notes</h2>
        /// <list type="bullet">
        /// <item><description>This API operation is used to apply for the activation of Qwen Health service for the current Alibaba Cloud account (<b>activated independently from the Internet-connected agent service</b>).</description></item>
        /// <item><description>Only Alibaba Cloud OpenAPI authentication (<c>qwenb2bmed:OpenService</c>) is required. It supports calls from the Alibaba Cloud account or authorized RAM users (<b>STS temporary roles are not supported</b>). The current version does not return additional service keys.</description></item>
        /// <item><description>The request body can be left empty or set to <c>{}</c> (when passing <c>{}</c>, include <c>Content-Type: application/json</c>). Do not include query parameters or extra fields. <b>Calling this API operation submits an activation application</b>.</description></item>
        /// <item><description>After activation takes effect: Call <c>MedicalAgentChat</c> for medical Q&amp;A or single-turn PDF health check report interpretation, and call <c>MedicalModelInference</c> to directly invoke authorized medical large language models.</description></item>
        /// </list>
        /// <h2>Response status, progress check, and independent response examples</h2>
        /// <remarks>
        /// <para>Note: Handle responses according to the following scenario examples. <c>orderId</c> and <c>spInstanceId</c> may be omitted depending on the status (<c>OPENING</c> does not necessarily include <c>spInstanceId</c>, and <c>ALREADY_OPENED</c> may only return <c>status</c>).</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Status value</th>
        /// <th>Description and what to do next</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td><c>OPENING</c></td>
        /// <td>The activation application has been accepted and is being processed. The health product does not have an independent entitlement query API operation. After an acceptance record is generated, you can invoke this API operation again at intervals to check the progress (returns the original order if still processing, and returns <c>ALREADY_OPENED</c> after taking effect. Do not treat this as a side-effect-free query, and do not invoke the Internet-connected version <c>ManageAgentEntitlements</c>).</td>
        /// </tr>
        /// <tr>
        /// <td><c>ACTIVE</c></td>
        /// <td>The service is activated and takes effect.</td>
        /// </tr>
        /// <tr>
        /// <td><c>ALREADY_OPENED</c></td>
        /// <td>The current account has already completed the activation. No need to apply again.</td>
        /// </tr>
        /// <tr>
        /// <td><c>ORDER_UNKNOWN</c></td>
        /// <td>The order status is temporarily unknown. Verify the order or contact service support. Do not commit repeatedly in succession.</td>
        /// </tr>
        /// <tr>
        /// <td><c>REJECTED</c></td>
        /// <td>The activation application was not approved. Verify the account qualifications or contact service support.</td>
        /// </tr>
        /// <tr>
        /// <td>Accepted response (HTTP <c>200</c>):</td>
        /// <td></td>
        /// </tr>
        /// </tbody></table>
        /// </remarks>
        /// <pre><code class="language-json">{&quot;status&quot;:&quot;OPENING&quot;,&quot;orderId&quot;:&quot;2000000000000001&quot;}
        /// </c></pre>
        /// <para>Activated response (HTTP <c>200</c>):</para>
        /// <pre><code class="language-json">{&quot;status&quot;:&quot;ALREADY_OPENED&quot;}
        /// </c></pre>
        /// <para>Failed response (such as HTTP <c>400</c>. The associate ID field in the fault body is <c>error.request_id</c>. Judge by <c>error.code</c>. <c>message</c> is for illustration only):</para>
        /// <pre><code class="language-json">{&quot;error&quot;:{&quot;code&quot;:&quot;INVALID_REQUEST&quot;,&quot;message&quot;:&quot;service activation failed&quot;,&quot;request_id&quot;:&quot;open-med-001&quot;}}
        /// </c></pre>
        /// <h2>Error codes</h2>
        /// <para>For business failures, read <c>error.code</c> and <c>error.message</c>. For troubleshooting, keep <c>error.request_id</c> and the response header <c>x-acs-request-id</c>.</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>HTTP status</th>
        /// <th>Error code</th>
        /// <th>Description and handling suggestions</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>400</td>
        /// <td><c>INVALID_REQUEST</c></td>
        /// <td>Keep the request body empty or <c>{}</c>. Do not pass extra fields, query parameters, or invalid JSON.</td>
        /// </tr>
        /// <tr>
        /// <td>403</td>
        /// <td><c>NANTIANMEN_ACCOUNT_UNVERIFIED</c></td>
        /// <td>Account identity verification failed. Use the Alibaba Cloud account or an authorized RAM user (<b>STS temporary roles are not supported</b>), and ensure that you have the <c>qwenb2bmed:OpenService</c> permission.</td>
        /// </tr>
        /// <tr>
        /// <td>409</td>
        /// <td><c>NANTIANMEN_ACCOUNT_ALREADY_BOUND</c></td>
        /// <td>The current account already has an associated activation record. Contact service support for verification.</td>
        /// </tr>
        /// <tr>
        /// <td>409</td>
        /// <td><c>NANTIANMEN_ORDER_OWNERSHIP_CONFLICT</c></td>
        /// <td>The order conflicts with the ownership of the current account. Provide the order ID and <c>x-acs-request-id</c> to contact service support.</td>
        /// </tr>
        /// <tr>
        /// <td>409</td>
        /// <td><c>NANTIANMEN_ORDER_MISMATCH</c></td>
        /// <td>The order information does not match. Keep the request ID and order ID to contact service support.</td>
        /// </tr>
        /// <tr>
        /// <td>413</td>
        /// <td><c>PAYLOAD_TOO_LARGE</c></td>
        /// <td>The request body exceeds the size limit. Send an empty body or <c>{}</c>.</td>
        /// </tr>
        /// <tr>
        /// <td>415</td>
        /// <td><c>UNSUPPORTED_MEDIA_TYPE</c></td>
        /// <td><c>Content-Type</c> must be <c>application/json</c>.</td>
        /// </tr>
        /// <tr>
        /// <td>503</td>
        /// <td><c>NANTIANMEN_ORDER_UNAVAILABLE</c></td>
        /// <td>The order status cannot be confirmed temporarily. Check again later. Do not submit applications repeatedly in succession.</td>
        /// </tr>
        /// <tr>
        /// <td>503</td>
        /// <td><c>NANTIANMEN_OPEN_UNAVAILABLE</c></td>
        /// <td>The activation service is temporarily unavailable or busy with concurrent requests. Try again later.</td>
        /// </tr>
        /// </tbody></table>
        /// </description>
        /// 
        /// <param name="request">
        /// OpenServiceRequest
        /// </param>
        /// 
        /// <returns>
        /// OpenServiceResponse
        /// </returns>
        public async Task<OpenServiceResponse> OpenServiceAsync(OpenServiceRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await OpenServiceWithOptionsAsync(request, headers, runtime);
        }

    }
}
