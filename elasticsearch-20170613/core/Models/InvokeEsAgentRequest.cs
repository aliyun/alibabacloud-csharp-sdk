// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Elasticsearch20170613.Models
{
    public class InvokeEsAgentRequest : TeaModel {
        /// <summary>
        /// <para>The request body in JSON-RPC 2.0 format.</para>
        /// <para>Unified request parameters (all located at the top level of the request body, not inside params):</para>
        /// <list type="bullet">
        /// <item><description>jsonrpc: String, required. The JSON-RPC version, fixed to 2.0. Example: 2.0.</description></item>
        /// <item><description>method: String, required. The method to call. For valid values, see the method list below. Example: session/prompt.</description></item>
        /// <item><description>id: String, optional. The request ID of the caller, which is passed through in the response. Example: 1774339902987004.</description></item>
        /// <item><description>params: Object, optional. The parameters corresponding to the method. For examples, see the supplementary instructions.</description></item>
        /// <item><description>sessionCode: String, optional. The exact query by session ID for session/list. Example: 49b82154-ac20-4f27-a6ec-eb5f4cfc5304.</description></item>
        /// <item><description>pageNum: Integer, optional. The page number for session/list. The default value is processed by the server. Example: 1.</description></item>
        /// <item><description>pageSize: Integer, optional. The number of entries per page for session/list. The default value is processed by the server. Example: 10.</description></item>
        /// </list>
        /// <para>Valid values for method:</para>
        /// <list type="bullet">
        /// <item><description>session/new: Creates a session and returns JSON.</description></item>
        /// <item><description>session/list: Queries the session list or a specific session and returns JSON.</description></item>
        /// <item><description>session/prompt: Sends a message and returns SSE.</description></item>
        /// <item><description>session/load: Resumes a connection from a breakpoint. Used only when _meta.isReload=true. Returns SSE.</description></item>
        /// <item><description>session/cancel: Cancels a running task under the session and returns JSON.</description></item>
        /// <item><description>session/delete: Deletes a session and returns JSON.</description></item>
        /// <item><description>session/hitlRespond: Submits a HITL user response and returns JSON.</description></item>
        /// </list>
        /// <para>Response modes: session/prompt and session/load return an SSE event stream with the Content-Type of text/event-stream. The format of each event is data: {JSON}. Other methods return a standard JSON response with the Content-Type of application/json.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///   &quot;jsonrpc&quot;: &quot;2.0&quot;,
        ///   &quot;id&quot;: 5,
        ///   &quot;method&quot;: &quot;session/list&quot;,
        ///   &quot;params&quot;: {},
        ///   &quot;pageNum&quot;: 1,
        ///   &quot;pageSize&quot;: 10
        /// }</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public Dictionary<string, object> Body { get; set; }

    }

}
