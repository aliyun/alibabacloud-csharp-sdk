// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.CS20151215.Models
{
    public class DescribeSessionResponseBody : TeaModel {
        /// <summary>
        /// <para>The session summary. The content varies depending on the session source and may be empty if no summary is generated.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;title&quot;:&quot;Query cluster status&quot;}</para>
        /// </summary>
        [NameInMap("abstract")]
        [Validation(Required=false)]
        public Dictionary<string, object> Abstract { get; set; }

        /// <summary>
        /// <para>The context provided when the session is created, such as the cluster ID. The specific fields depend on the session scenario and may be empty if not provided.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;cluster_id&quot;:&quot;c0123456789abcdef0123456789abcdef&quot;}</para>
        /// </summary>
        [NameInMap("context")]
        [Validation(Required=false)]
        public Dictionary<string, object> Context { get; set; }

        /// <summary>
        /// <para>The time when the session was created, in RFC 3339 format and UTC time zone.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-04-22T05:56:09Z</para>
        /// </summary>
        [NameInMap("create_time")]
        [Validation(Required=false)]
        public string CreateTime { get; set; }

        /// <summary>
        /// <para>The session mode. agent indicates agent mode, and chat indicates conversation mode.</para>
        /// 
        /// <b>Example:</b>
        /// <para>agent</para>
        /// </summary>
        [NameInMap("mode")]
        [Validation(Required=false)]
        public string Mode { get; set; }

        /// <summary>
        /// <para>The session ID, which is the same as the SessionID in the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3ab93bc4c0f842f18f12db2ea11cbfa7</para>
        /// </summary>
        [NameInMap("session_id")]
        [Validation(Required=false)]
        public string SessionId { get; set; }

        /// <summary>
        /// <para>The session source, which may be empty. To confirm the source, call ListSessions and check the source field of the corresponding session.</para>
        /// 
        /// <b>Example:</b>
        /// <para>user</para>
        /// </summary>
        [NameInMap("source")]
        [Validation(Required=false)]
        public string Source { get; set; }

        /// <summary>
        /// <para>The session title.</para>
        /// 
        /// <b>Example:</b>
        /// <para>&quot;Help me diagnose the cluster&quot;</para>
        /// </summary>
        [NameInMap("title")]
        [Validation(Required=false)]
        public string Title { get; set; }

        /// <summary>
        /// <para>The time when the session was last updated, in RFC 3339 format and UTC time zone.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-04-22T05:56:09Z</para>
        /// </summary>
        [NameInMap("update_time")]
        [Validation(Required=false)]
        public string UpdateTime { get; set; }

    }

}
