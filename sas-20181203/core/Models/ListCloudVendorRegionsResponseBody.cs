// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ListCloudVendorRegionsResponseBody : TeaModel {
        /// <summary>
        /// <para>The response code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The total number of entries.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("Count")]
        [Validation(Required=false)]
        public int? Count { get; set; }

        /// <summary>
        /// <para>The list of region information supported by the cloud provider.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public List<ListCloudVendorRegionsResponseBodyData> Data { get; set; }
        public class ListCloudVendorRegionsResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The area to which the region belongs. The value varies based on the Vendor type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para>If <b>Vendor</b> is set to Tencent:</para>
            /// <list type="bullet">
            /// <item><description><b>cn</b>: China</description></item>
            /// <item><description><b>southeast_asia</b>: Southeast Asia</description></item>
            /// <item><description><b>northeast_asia</b>: Northeast Asia</description></item>
            /// <item><description><b>southern_asia</b>: South Asia</description></item>
            /// <item><description><b>north_America</b>: North America</description></item>
            /// <item><description><b>south_America</b>: South America</description></item>
            /// <item><description><b>western_America</b>: Western US</description></item>
            /// <item><description><b>eastern_America</b>: Eastern US</description></item>
            /// <item><description><b>european</b>: Europe</description></item>
            /// </list>
            /// </description></item>
            /// <item><description><para>If <b>Vendor</b> is set to HUAWEICLOUD:</para>
            /// <list type="bullet">
            /// <item><description><b>cn</b>: China</description></item>
            /// <item><description><b>africa</b>: Africa</description></item>
            /// <item><description><b>latin_america</b>: Latin America</description></item>
            /// <item><description><b>asia</b>: Asia-Pacific</description></item>
            /// </list>
            /// </description></item>
            /// <item><description><para>If <b>Vendor</b> is set to Azure:</para>
            /// <list type="bullet">
            /// <item><description><b>middle_east</b>: Middle East</description></item>
            /// <item><description><b>south_america</b>: South America</description></item>
            /// <item><description><b>canada</b>: Canada</description></item>
            /// <item><description><b>asia_pacific</b>: Asia-Pacific</description></item>
            /// <item><description><b>europe</b>: Europe</description></item>
            /// <item><description><b>africa</b>: Africa</description></item>
            /// <item><description><b>us</b>: United States</description></item>
            /// <item><description><b>other</b>: Other</description></item>
            /// </list>
            /// </description></item>
            /// <item><description><para>If <b>Vendor</b> is set to AWS:</para>
            /// <list type="bullet">
            /// <item><description><b>cn</b>: China</description></item>
            /// <item><description><b>us</b>: United States</description></item>
            /// <item><description><b>eu</b>: Europe</description></item>
            /// <item><description><b>asia</b>: Asia-Pacific region</description></item>
            /// <item><description><b>south_america</b>: South America</description></item>
            /// <item><description><b>me</b>: Middle East</description></item>
            /// <item><description><b>ca</b>: Canada</description></item>
            /// <item><description><b>af</b>: Africa</description></item>
            /// </list>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>cn</para>
            /// </summary>
            [NameInMap("Area")]
            [Validation(Required=false)]
            public string Area { get; set; }

            /// <summary>
            /// <para>Indicates whether the region is configured as a synchronization site by other sites. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: Not configured by other sites.</description></item>
            /// <item><description><b>1</b>: Configured by other sites.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Disable")]
            [Validation(Required=false)]
            public int? Disable { get; set; }

            /// <summary>
            /// <para>The region ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou</para>
            /// </summary>
            [NameInMap("RegionId")]
            [Validation(Required=false)]
            public string RegionId { get; set; }

            /// <summary>
            /// <para>Indicates whether the region is configured as a synchronization region by the current site. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: Not configured.</description></item>
            /// <item><description><b>1</b>: Configured.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("Selected")]
            [Validation(Required=false)]
            public int? Selected { get; set; }

        }

        /// <summary>
        /// <para>The HTTP status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("HttpStatusCode")]
        [Validation(Required=false)]
        public int? HttpStatusCode { get; set; }

        /// <summary>
        /// <para>The detailed information about the error code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>successful</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The unique identifier generated by Alibaba Cloud for the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>C87EC6AD-4590-5546-9DF6-B8956579D***</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The call status. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: The operation is successful.</description></item>
        /// <item><description><b>false</b>: The operation fails.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
