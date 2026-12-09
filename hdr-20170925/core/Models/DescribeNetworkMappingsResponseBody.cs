// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hdr20170925.Models
{
    public class DescribeNetworkMappingsResponseBody : TeaModel {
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
        /// <para>The vSwitch mappings.</para>
        /// </summary>
        [NameInMap("NetworkMappings")]
        [Validation(Required=false)]
        public DescribeNetworkMappingsResponseBodyNetworkMappings NetworkMappings { get; set; }
        public class DescribeNetworkMappingsResponseBodyNetworkMappings : TeaModel {
            /// <summary>
            /// <para>The list of vSwitch mappings.</para>
            /// </summary>
            [NameInMap("NetworkMapping")]
            [Validation(Required=false)]
            public List<DescribeNetworkMappingsResponseBodyNetworkMappingsNetworkMapping> NetworkMapping { get; set; }
            public class DescribeNetworkMappingsResponseBodyNetworkMappingsNetworkMapping : TeaModel {
                /// <summary>
                /// <para>The creation time in ISO 8601 format.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-10-15T03:37:11Z</para>
                /// </summary>
                [NameInMap("CreateTime")]
                [Validation(Required=false)]
                public string CreateTime { get; set; }

                /// <summary>
                /// <para>The error code returned when the mapping is inconsistent, in the format of an i18n error code key. This field is not returned by the current query operation.</para>
                /// 
                /// <b>Example:</b>
                /// <para>hdr.networkMapping.primaryNetworkNotExist</para>
                /// </summary>
                [NameInMap("ErrorCode")]
                [Validation(Required=false)]
                public string ErrorCode { get; set; }

                /// <summary>
                /// <para>The parameters attached to the error code, in JSON string format, used to fill placeholders in the error message. This field is not returned by the current query operation.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;primaryNetworkName&quot;:&quot;vsw-A&quot;}</para>
                /// </summary>
                [NameInMap("ErrorParams")]
                [Validation(Required=false)]
                public string ErrorParams { get; set; }

                /// <summary>
                /// <para>The network mapping ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>nm-000lzfxh3rh93zxxz39h</para>
                /// </summary>
                [NameInMap("NetworkMappingId")]
                [Validation(Required=false)]
                public string NetworkMappingId { get; set; }

                /// <summary>
                /// <para>The infrastructure ID of the primary site. Used for non-cloud disaster recovery.</para>
                /// 
                /// <b>Example:</b>
                /// <para>is-000ycsaug4umgcaacgmu</para>
                /// </summary>
                [NameInMap("PrimaryInfrastructureId")]
                [Validation(Required=false)]
                public string PrimaryInfrastructureId { get; set; }

                /// <summary>
                /// <para>The vSwitch details of the primary site.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;name&quot;:&quot;abc&quot;}</para>
                /// </summary>
                [NameInMap("PrimaryNetworkDetail")]
                [Validation(Required=false)]
                public string PrimaryNetworkDetail { get; set; }

                /// <summary>
                /// <para>The vSwitch ID of the primary site.</para>
                /// 
                /// <b>Example:</b>
                /// <para>vsw-bp1fzplnv9tjfhp3nd9</para>
                /// </summary>
                [NameInMap("PrimaryNetworkId")]
                [Validation(Required=false)]
                public string PrimaryNetworkId { get; set; }

                /// <summary>
                /// <para>The vSwitch name of the primary site.</para>
                /// 
                /// <b>Example:</b>
                /// <para>vsw-A</para>
                /// </summary>
                [NameInMap("PrimaryNetworkName")]
                [Validation(Required=false)]
                public string PrimaryNetworkName { get; set; }

                /// <summary>
                /// <para>The infrastructure ID of the secondary site. Used for non-cloud disaster recovery.</para>
                /// 
                /// <b>Example:</b>
                /// <para>is-0005jzh1nb1tnjhhjnt1</para>
                /// </summary>
                [NameInMap("SecondaryInfrastructureId")]
                [Validation(Required=false)]
                public string SecondaryInfrastructureId { get; set; }

                /// <summary>
                /// <para>The vSwitch details of the secondary site.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;name&quot;:&quot;abc&quot;}</para>
                /// </summary>
                [NameInMap("SecondaryNetworkDetail")]
                [Validation(Required=false)]
                public string SecondaryNetworkDetail { get; set; }

                /// <summary>
                /// <para>The vSwitch ID of the secondary site.</para>
                /// 
                /// <b>Example:</b>
                /// <para>vsw-j6cqa0wy6k4uqs0eyok</para>
                /// </summary>
                [NameInMap("SecondaryNetworkId")]
                [Validation(Required=false)]
                public string SecondaryNetworkId { get; set; }

                /// <summary>
                /// <para>The vSwitch name of the secondary site.</para>
                /// 
                /// <b>Example:</b>
                /// <para>vsw-B</para>
                /// </summary>
                [NameInMap("SecondaryNetworkName")]
                [Validation(Required=false)]
                public string SecondaryNetworkName { get; set; }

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
                /// <para>The resource mapping type. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>DR: Production to disaster recovery.</description></item>
                /// <item><description>DRILL: Production to drill.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>DR</para>
                /// </summary>
                [NameInMap("SiteScopeType")]
                [Validation(Required=false)]
                public string SiteScopeType { get; set; }

                /// <summary>
                /// <para>The mapping consistency status. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>compliant: Consistent.</description></item>
                /// <item><description>notcompliant: Inconsistent.</description></item>
                /// <item><description>creating: Creating.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>compliant</para>
                /// </summary>
                [NameInMap("Status")]
                [Validation(Required=false)]
                public string Status { get; set; }

                /// <summary>
                /// <para>The associated zone mapping ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>zm-000000000001</para>
                /// </summary>
                [NameInMap("ZoneMappingId")]
                [Validation(Required=false)]
                public string ZoneMappingId { get; set; }

            }

        }

        /// <summary>
        /// <para>The request ID. It is generated and passed through by the POP gateway for troubleshooting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>01A20C92-85F8-8883-9741-74FFCEA51C9B</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the call was successful. If the value is false, the gateway maps the Code and Message to an API error.</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
