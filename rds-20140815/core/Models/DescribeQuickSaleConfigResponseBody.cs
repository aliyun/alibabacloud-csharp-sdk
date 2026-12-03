// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Rds20140815.Models
{
    public class DescribeQuickSaleConfigResponseBody : TeaModel {
        /// <summary>
        /// <para>The commodity code. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>rds: subscription</para>
        /// </description></item>
        /// <item><description><para>bards: pay-as-you-go</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>rds</para>
        /// </summary>
        [NameInMap("Commodity")]
        [Validation(Required=false)]
        public string Commodity { get; set; }

        /// <summary>
        /// <para>The commodity configuration details.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;cn-hangzhou&quot;:{&quot;MySQL&quot;:{&quot;8.0&quot;:{&quot;Basic&quot;:{&quot;cloud_essd0&quot;:[{&quot;engineVersion&quot;:&quot;8.0&quot;,&quot;commodity&quot;:&quot;rds&quot;,&quot;specification&quot;:[{&quot;classBlock&quot;:{&quot;standards&quot;:&quot;General-purpose&quot;,&quot;classCode&quot;:&quot;mysql.n2e.medium.1&quot;,&quot;description&quot;:&quot;2 vCPUs, 4GB RAM&quot;},&quot;storageBlock&quot;:{&quot;min&quot;:&quot;20&quot;,&quot;max&quot;:&quot;30000&quot;,&quot;step&quot;:&quot;5&quot;},&quot;zoneIdList&quot;:&quot;cn-hangzhou-j,cn-hangzhou-e,cn-hangzhou-k&quot;}],&quot;nodeType&quot;:&quot;Basic&quot;,&quot;regionId&quot;:&quot;cn-hangzhou&quot;,&quot;engine&quot;:&quot;MySQL&quot;,&quot;storageType&quot;:&quot;cloud_essd0&quot;}]}}}}}</para>
        /// </summary>
        [NameInMap("Items")]
        [Validation(Required=false)]
        public Dictionary<string, object> Items { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5DFFE9EC-3369-5937-A4E2-507C0C86A4C6</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
