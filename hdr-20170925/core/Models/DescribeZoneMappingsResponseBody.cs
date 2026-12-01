// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hdr20170925.Models
{
    public class DescribeZoneMappingsResponseBody : TeaModel {
        /// <summary>
        /// <para>The return code. The value is 200 if the call is successful, or a numeric string corresponding to the error code if the call fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The return message. The value is successful if the call is successful, or the error description if the call fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>successful</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID. This ID is generated and passed through by the POP gateway for troubleshooting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>01A20C92-85F8-8883-9741-74FFCEA51C9B</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the call is successful. If the value is false, the gateway maps the response to an API error based on the Code and Message values.</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

        /// <summary>
        /// <para>The zone mappings.</para>
        /// </summary>
        [NameInMap("ZoneMappings")]
        [Validation(Required=false)]
        public DescribeZoneMappingsResponseBodyZoneMappings ZoneMappings { get; set; }
        public class DescribeZoneMappingsResponseBodyZoneMappings : TeaModel {
            /// <summary>
            /// <para>The list of zone mappings.</para>
            /// </summary>
            [NameInMap("ZoneMapping")]
            [Validation(Required=false)]
            public List<DescribeZoneMappingsResponseBodyZoneMappingsZoneMapping> ZoneMapping { get; set; }
            public class DescribeZoneMappingsResponseBodyZoneMappingsZoneMapping : TeaModel {
                /// <summary>
                /// <para>The infrastructure ID of the production site. Used for non-cloud disaster recovery.</para>
                /// 
                /// <b>Example:</b>
                /// <para>is-000ycsaug4umgcaacgmu</para>
                /// </summary>
                [NameInMap("PrimaryInfrastructureId")]
                [Validation(Required=false)]
                public string PrimaryInfrastructureId { get; set; }

                /// <summary>
                /// <para>The region of the production site.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cn-hangzhou</para>
                /// </summary>
                [NameInMap("PrimaryRegionId")]
                [Validation(Required=false)]
                public string PrimaryRegionId { get; set; }

                /// <summary>
                /// <para>The zone ID of the production site.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cn-hongkong-d</para>
                /// </summary>
                [NameInMap("PrimaryZoneId")]
                [Validation(Required=false)]
                public string PrimaryZoneId { get; set; }

                /// <summary>
                /// <para>The zone name of the production site.</para>
                /// 
                /// <b>Example:</b>
                /// <para>China (Zhangjiakou) Zone A</para>
                /// </summary>
                [NameInMap("PrimaryZoneName")]
                [Validation(Required=false)]
                public string PrimaryZoneName { get; set; }

                /// <summary>
                /// <para>The infrastructure ID of the disaster recovery site. Used for non-cloud disaster recovery.</para>
                /// 
                /// <b>Example:</b>
                /// <para>is-0005jzh1nb1tnjhhjnt1</para>
                /// </summary>
                [NameInMap("SecondaryInfrastructureId")]
                [Validation(Required=false)]
                public string SecondaryInfrastructureId { get; set; }

                /// <summary>
                /// <para>The region of the disaster recovery site.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cn-shanghai</para>
                /// </summary>
                [NameInMap("SecondaryRegionId")]
                [Validation(Required=false)]
                public string SecondaryRegionId { get; set; }

                /// <summary>
                /// <para>The zone ID of the disaster recovery site.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cn-hongkong-c</para>
                /// </summary>
                [NameInMap("SecondaryZoneId")]
                [Validation(Required=false)]
                public string SecondaryZoneId { get; set; }

                /// <summary>
                /// <para>The zone name of the disaster recovery site.</para>
                /// 
                /// <b>Example:</b>
                /// <para>China (Hong Kong) Zone B</para>
                /// </summary>
                [NameInMap("SecondaryZoneName")]
                [Validation(Required=false)]
                public string SecondaryZoneName { get; set; }

                /// <summary>
                /// <para>The site pair ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>s-0007l1j3pd3vpljjlpv3</para>
                /// </summary>
                [NameInMap("SitePairId")]
                [Validation(Required=false)]
                public string SitePairId { get; set; }

                /// <summary>
                /// <para>An unused reserved field. The value is always false.</para>
                /// </summary>
                [NameInMap("WillCreate")]
                [Validation(Required=false)]
                public bool? WillCreate { get; set; }

                /// <summary>
                /// <para>The zone mapping ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>zm-000zdtbvh5vnhdbbdhnv</para>
                /// </summary>
                [NameInMap("ZoneMappingId")]
                [Validation(Required=false)]
                public string ZoneMappingId { get; set; }

            }

        }

    }

}
