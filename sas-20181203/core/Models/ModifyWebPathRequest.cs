// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ModifyWebPathRequest : TeaModel {
        /// <summary>
        /// <para>The web path configuration information in JSON format. The JSON string contains the following fields:</para>
        /// <list type="bullet">
        /// <item><description><b>webPathType</b>: the web path type.</description></item>
        /// <item><description><b>webPath</b>: the web path.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///       &quot;webPathType&quot;: &quot;customize&quot;,
        ///       &quot;webPath&quot;: &quot;/root/www****&quot;
        /// }</para>
        /// </summary>
        [NameInMap("Config")]
        [Validation(Required=false)]
        public string Config { get; set; }

        /// <summary>
        /// <para>The ID of the member accounts in the resource folder (Alibaba Cloud account).</para>
        /// <remarks>
        /// <para>You can invoke the <a href="~~DescribeMonitorAccounts~~">DescribeMonitorAccounts</a> operation to obtain this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>127608589417****</para>
        /// </summary>
        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

        /// <summary>
        /// <para>The asset protected by web directory protection in JSON format. The JSON string contains the following fields:</para>
        /// <list type="bullet">
        /// <item><description><b>target</b>: the protected asset.</description></item>
        /// <item><description><b>targetType</b>: the asset type. Set the value to uuid.</description></item>
        /// <item><description><b>flag</b>: the operation type.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;target&quot;:&quot;0186127a-d33e-4d0c-94fb-8f25f87bc69f&quot;,&quot;targetType&quot;:&quot;uuid&quot;,&quot;flag&quot;:&quot;add&quot;}]</para>
        /// </summary>
        [NameInMap("Target")]
        [Validation(Required=false)]
        public string Target { get; set; }

        /// <summary>
        /// <para>The configuration type. Set the value to <b>web_path</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>web_path</para>
        /// </summary>
        [NameInMap("Type")]
        [Validation(Required=false)]
        public string Type { get; set; }

    }

}
