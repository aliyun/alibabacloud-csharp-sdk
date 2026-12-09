// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hdr20170925.Models
{
    public class DescribeSitePairSecurityGroupMappingsResponseBody : TeaModel {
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
        /// <para>The request ID. It is generated and passed through by the POP gateway for troubleshooting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>01A20C92-85F8-8883-9741-74FFCEA51C9B</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The security group mappings.</para>
        /// </summary>
        [NameInMap("SecurityGroupMappings")]
        [Validation(Required=false)]
        public DescribeSitePairSecurityGroupMappingsResponseBodySecurityGroupMappings SecurityGroupMappings { get; set; }
        public class DescribeSitePairSecurityGroupMappingsResponseBodySecurityGroupMappings : TeaModel {
            /// <summary>
            /// <para>The list of security group mappings.</para>
            /// </summary>
            [NameInMap("SecurityGroupMapping")]
            [Validation(Required=false)]
            public List<DescribeSitePairSecurityGroupMappingsResponseBodySecurityGroupMappingsSecurityGroupMapping> SecurityGroupMapping { get; set; }
            public class DescribeSitePairSecurityGroupMappingsResponseBodySecurityGroupMappingsSecurityGroupMapping : TeaModel {
                /// <summary>
                /// <para>Specifies whether to automatically synchronize security group rules. If the value is true, changes to the rules at the primary site are automatically synchronized to the secondary site. Only the synchronization direction from the primary site to the secondary site is supported.</para>
                /// </summary>
                [NameInMap("AutoSyncRule")]
                [Validation(Required=false)]
                public bool? AutoSyncRule { get; set; }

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
                /// <para>The error code returned when the mapping is inconsistent. The value is an i18n error code key. This field is not returned by the current query operation.</para>
                /// 
                /// <b>Example:</b>
                /// <para>hdr.securityGroupMapping.primarySecurityGroupNotExist</para>
                /// </summary>
                [NameInMap("ErrorCode")]
                [Validation(Required=false)]
                public string ErrorCode { get; set; }

                /// <summary>
                /// <para>The parameters attached to the error code, in JSON string format, used to fill placeholders in the error message. This field is not returned by the current query operation.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;primarySecurityGroupName&quot;:&quot;sg-A&quot;}</para>
                /// </summary>
                [NameInMap("ErrorParams")]
                [Validation(Required=false)]
                public string ErrorParams { get; set; }

                /// <summary>
                /// <para>The ID of the primary site infrastructure. Used for non-cloud disaster recovery.</para>
                /// 
                /// <b>Example:</b>
                /// <para>is-000ycsaug4umgcaacgmu</para>
                /// </summary>
                [NameInMap("PrimaryInfrastructureId")]
                [Validation(Required=false)]
                public string PrimaryInfrastructureId { get; set; }

                /// <summary>
                /// <para>The details of the primary site security group.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;name&quot;:&quot;abc&quot;}</para>
                /// </summary>
                [NameInMap("PrimarySecurityGroupDetail")]
                [Validation(Required=false)]
                public string PrimarySecurityGroupDetail { get; set; }

                /// <summary>
                /// <para>The ID of the primary site security group.</para>
                /// 
                /// <b>Example:</b>
                /// <para>sg-bp11lb79hvf513bp9z</para>
                /// </summary>
                [NameInMap("PrimarySecurityGroupId")]
                [Validation(Required=false)]
                public string PrimarySecurityGroupId { get; set; }

                /// <summary>
                /// <para>The name of the primary site security group.</para>
                /// 
                /// <b>Example:</b>
                /// <para>sg-A</para>
                /// </summary>
                [NameInMap("PrimarySecurityGroupName")]
                [Validation(Required=false)]
                public string PrimarySecurityGroupName { get; set; }

                /// <summary>
                /// <para>The ID of the secondary site infrastructure. Used for non-cloud disaster recovery.</para>
                /// 
                /// <b>Example:</b>
                /// <para>is-0005jzh1nb1tnjhhjnt1</para>
                /// </summary>
                [NameInMap("SecondaryInfrastructureId")]
                [Validation(Required=false)]
                public string SecondaryInfrastructureId { get; set; }

                /// <summary>
                /// <para>The details of the secondary site security group.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;name&quot;:&quot;abc&quot;}</para>
                /// </summary>
                [NameInMap("SecondarySecurityGroupDetail")]
                [Validation(Required=false)]
                public string SecondarySecurityGroupDetail { get; set; }

                /// <summary>
                /// <para>The ID of the secondary site security group.</para>
                /// 
                /// <b>Example:</b>
                /// <para>sg-j6ccwmiks6qgcem0ka</para>
                /// </summary>
                [NameInMap("SecondarySecurityGroupId")]
                [Validation(Required=false)]
                public string SecondarySecurityGroupId { get; set; }

                /// <summary>
                /// <para>The name of the secondary site security group.</para>
                /// 
                /// <b>Example:</b>
                /// <para>sg-B</para>
                /// </summary>
                [NameInMap("SecondarySecurityGroupName")]
                [Validation(Required=false)]
                public string SecondarySecurityGroupName { get; set; }

                /// <summary>
                /// <para>The ID of the security group mapping.</para>
                /// 
                /// <b>Example:</b>
                /// <para>nm-000s6m4oayoga6446ago</para>
                /// </summary>
                [NameInMap("SecurityGroupMappingId")]
                [Validation(Required=false)]
                public string SecurityGroupMappingId { get; set; }

                /// <summary>
                /// <para>The ID of the site pair.</para>
                /// 
                /// <b>Example:</b>
                /// <para>s-0007l1j3pd3vpljjlpv3</para>
                /// </summary>
                [NameInMap("SitePairId")]
                [Validation(Required=false)]
                public string SitePairId { get; set; }

                /// <summary>
                /// <para>The resource mapping type. Valid values: DR: production to disaster recovery, and DRILL: production to drill.</para>
                /// 
                /// <b>Example:</b>
                /// <para>DR</para>
                /// </summary>
                [NameInMap("SiteScopeType")]
                [Validation(Required=false)]
                public string SiteScopeType { get; set; }

                /// <summary>
                /// <para>The consistency status of the mapping. Valid values: compliant: consistent, notcompliant: inconsistent, and creating: creating.</para>
                /// 
                /// <b>Example:</b>
                /// <para>compliant</para>
                /// </summary>
                [NameInMap("Status")]
                [Validation(Required=false)]
                public string Status { get; set; }

            }

        }

        /// <summary>
        /// <para>Indicates whether the call was successful. If the value is false, the gateway maps the response to an API error based on the Code and Message.</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
