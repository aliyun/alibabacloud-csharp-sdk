// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class DescribeRegionsResponseBody : TeaModel {
        /// <summary>
        /// <para>The region ID.</para>
        /// </summary>
        [NameInMap("regions")]
        [Validation(Required=false)]
        public List<DescribeRegionsResponseBodyRegions> Regions { get; set; }
        public class DescribeRegionsResponseBodyRegions : TeaModel {
            /// <summary>
            /// <para>The data redundancy type.</para>
            /// </summary>
            [NameInMap("dataRedundancyType")]
            [Validation(Required=false)]
            public List<string> DataRedundancyType { get; set; }

            /// <summary>
            /// <para>The Simple Log Service VPC internal endpoint.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou-internal.log.aliyuncs.com</para>
            /// </summary>
            [NameInMap("internalEndpoint")]
            [Validation(Required=false)]
            public string InternalEndpoint { get; set; }

            /// <summary>
            /// <para>The Simple Log Service public endpoint.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou.log.aliyuncs.com</para>
            /// </summary>
            [NameInMap("internetEndpoint")]
            [Validation(Required=false)]
            public string InternetEndpoint { get; set; }

            /// <summary>
            /// <para>The Simple Log Service internal endpoint.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou-intranet.log.aliyuncs.com</para>
            /// </summary>
            [NameInMap("intranetEndpoint")]
            [Validation(Required=false)]
            public string IntranetEndpoint { get; set; }

            /// <summary>
            /// <para>The Simple Log Service region name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>China (Hangzhou)</para>
            /// </summary>
            [NameInMap("localName")]
            [Validation(Required=false)]
            public string LocalName { get; set; }

            /// <summary>
            /// <para>SLS region</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou</para>
            /// </summary>
            [NameInMap("region")]
            [Validation(Required=false)]
            public string Region { get; set; }

        }

    }

}
