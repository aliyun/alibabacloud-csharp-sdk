// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class PutIncidentCommandRequest : TeaModel {
        /// <summary>
        /// <para>The event command passed as a JSON string. The <c>command</c> field specifies the operation to execute. For example, <c>CLAIM</c> indicates claiming an event. Other fields depend on the selected command. When constructing an HTTP query string directly, URL-encode this value.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;command&quot;:&quot;CLAIM&quot;}</para>
        /// </summary>
        [NameInMap("commandContent")]
        [Validation(Required=false)]
        public string CommandContent { get; set; }

        /// <summary>
        /// <para>The session JWT of the event handling page. This value is obtained from the <c>sessionId</c> parameter in the page URL and is used to identify the calling user and the workspace.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[REDACTED JWT]</para>
        /// </summary>
        [NameInMap("session")]
        [Validation(Required=false)]
        public string Session { get; set; }

        /// <summary>
        /// <para>The operation JWT used for event handling. When executing regular event commands, use an unexpired token that is issued after logon and matches the current calling identity.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[REDACTED JWT]</para>
        /// </summary>
        [NameInMap("token")]
        [Validation(Required=false)]
        public string Token { get; set; }

        /// <summary>
        /// <para>The CloudMonitor workspace ID. When calling this operation from the console, pass the ID of the workspace to which the target event belongs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>default-cms-1234567890123456-cn-hangzhou</para>
        /// </summary>
        [NameInMap("workspace")]
        [Validation(Required=false)]
        public string Workspace { get; set; }

    }

}
