// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DescribeUuidVulNumClassifyStatisticResponseBody : TeaModel {
        /// <summary>
        /// <para>The vulnerability statistics returned based on the unique identifiers of assets. The keys of the map are the server UUIDs or image IDs specified in the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;1234567890abcdef1234567890abcdef&quot;:{&quot;CveNum&quot;:1,&quot;EmgNum&quot;:0,&quot;SysNum&quot;:0,&quot;CmsNum&quot;:0,&quot;AppNum&quot;:0,&quot;ScaNum&quot;:2,&quot;VulAsapSum&quot;:1,&quot;VulLaterSum&quot;:1,&quot;VulNntfSum&quot;:1,&quot;SysAsapNum&quot;:1}}</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public Dictionary<string, DataValue> Data { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>FDF7B8D9-8493-4B90-8D13-E0C1FFCE5F97</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
