// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_enterprise20181101.Models
{
    public class ExecuteDataExportRequest : TeaModel {
        /// <summary>
        /// <para>The execution parameters:</para>
        /// <pre><code class="language-json">{
        ///   &quot;mode&quot; : &quot;FAST&quot;,  // The data export mode. Default value: FAST. NORMAL allows interruptions.
        ///   &quot;encoding&quot; : &quot;UTF8&quot;,  // The encoding format.
        ///   &quot;startTime&quot; : &quot;2022-12-22 00:00:00&quot;,  // The start time of the export.
        ///   &quot;transaction&quot; : false,    // Specifies whether to enable transactions.
        ///   &quot;fileType&quot; : &quot;SQL&quot;    // The export format.
        /// }
        /// </c></pre>
        /// <remarks>
        /// <para>In addition to the values shown in the preceding example, mode, encoding, and fileType also support the following values:</para>
        /// <list type="bullet">
        /// <item><description>mode: NORMAL.</description></item>
        /// <item><description>encoding: UTF8MB4, GB2312, ISO_8859_1, GBK, LATAIN1, and CP1252.</description></item>
        /// <item><description>fileType: XLSX, CSV, JSON, and TXT.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>{    &quot;fileType&quot;: &quot;CSV&quot;,    &quot;encoding&quot;: &quot;&quot;  }</para>
        /// </summary>
        [NameInMap("ActionDetail")]
        [Validation(Required=false)]
        public Dictionary<string, object> ActionDetail { get; set; }

        /// <summary>
        /// <para>The ticket ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1234</para>
        /// </summary>
        [NameInMap("OrderId")]
        [Validation(Required=false)]
        public long? OrderId { get; set; }

        /// <summary>
        /// <para>The Alibaba Cloud account UID of the user who actually calls the API. &lt;props=&quot;china&quot;&gt;For more information, see <a href="https://help.aliyun.com/document_detail/2835451.html">Specify the API caller</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>21400447956867****</para>
        /// </summary>
        [NameInMap("RealLoginUserUid")]
        [Validation(Required=false)]
        public string RealLoginUserUid { get; set; }

        /// <summary>
        /// <para>The tenant ID.</para>
        /// <remarks>
        /// <para>To obtain the tenant ID, move the pointer over the profile picture in the upper-right corner of the console. For more information, see <a href="https://help.aliyun.com/document_detail/181330.html">View tenant information</a>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>-1</para>
        /// </summary>
        [NameInMap("Tid")]
        [Validation(Required=false)]
        public long? Tid { get; set; }

    }

}
