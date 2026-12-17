// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class GetIntegrationPolicyResponseBody : TeaModel {
        /// <summary>
        /// <para>The access policy.</para>
        /// </summary>
        [NameInMap("policy")]
        [Validation(Required=false)]
        public GetIntegrationPolicyResponseBodyPolicy Policy { get; set; }
        public class GetIntegrationPolicyResponseBodyPolicy : TeaModel {
            /// <summary>
            /// <para>The names of all components installed in this policy.</para>
            /// </summary>
            [NameInMap("addonNames")]
            [Validation(Required=false)]
            public List<string> AddonNames { get; set; }

            /// <summary>
            /// <para>The policy version.</para>
            /// 
            /// <b>Example:</b>
            /// <para>v2</para>
            /// </summary>
            [NameInMap("apiVersion")]
            [Validation(Required=false)]
            public string ApiVersion { get; set; }

            /// <summary>
            /// <para>The information about the bound resources.</para>
            /// </summary>
            [NameInMap("bindResource")]
            [Validation(Required=false)]
            public GetIntegrationPolicyResponseBodyPolicyBindResource BindResource { get; set; }
            public class GetIntegrationPolicyResponseBodyPolicyBindResource : TeaModel {
                /// <summary>
                /// <para>The internal API server connectivity of the cluster attached to the access policy. This field is returned only when you query a single Container Service (CS) policy and obtain the internal load balancer information.</para>
                /// </summary>
                [NameInMap("apiServerAccess")]
                [Validation(Required=false)]
                public GetIntegrationPolicyResponseBodyPolicyBindResourceApiServerAccess ApiServerAccess { get; set; }
                public class GetIntegrationPolicyResponseBodyPolicyBindResourceApiServerAccess : TeaModel {
                    /// <summary>
                    /// <para>The access control type of the Classic Load Balancer (CLB) listener. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>off: Disabled.</description></item>
                    /// <item><description>white: Whitelist.</description></item>
                    /// <item><description>black: Blacklist.
                    /// This field is omitted for Network Load Balancer (NLB) instances.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>white</para>
                    /// </summary>
                    [NameInMap("aclType")]
                    [Validation(Required=false)]
                    public string AclType { get; set; }

                    /// <summary>
                    /// <para>Indicates whether the control plane can access the internal API server. If this field is not returned, the accessibility cannot be determined in the current query.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("controlPlaneAccessible")]
                    [Validation(Required=false)]
                    public bool? ControlPlaneAccessible { get; set; }

                    /// <summary>
                    /// <para>Indicates whether the data plane can access the internal API server. If this field is not returned, the accessibility cannot be determined in the current query.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>false</para>
                    /// </summary>
                    [NameInMap("dataPlaneAccessible")]
                    [Validation(Required=false)]
                    public bool? DataPlaneAccessible { get; set; }

                    /// <summary>
                    /// <para>The access control entries for the internal API server port listener. Bare IP addresses are normalized to /32 or /128. This field is omitted for Network Load Balancer (NLB) instances.</para>
                    /// </summary>
                    [NameInMap("entries")]
                    [Validation(Required=false)]
                    public List<string> Entries { get; set; }

                    /// <summary>
                    /// <para>The ID of the internal load balancer instance for the control plane. Both Classic Load Balancer (CLB) instances with the lb- prefix and Network Load Balancer (NLB) instances with the nlb- prefix are supported.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>lb-bp1example123456789</para>
                    /// </summary>
                    [NameInMap("loadBalancerId")]
                    [Validation(Required=false)]
                    public string LoadBalancerId { get; set; }

                }

                /// <summary>
                /// <para>The cluster ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>00b1630f02814f95a9bce717d8d56bb2</para>
                /// </summary>
                [NameInMap("clusterId")]
                [Validation(Required=false)]
                public string ClusterId { get; set; }

                /// <summary>
                /// <para>The cluster type.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ManagedKubernetes</para>
                /// </summary>
                [NameInMap("clusterType")]
                [Validation(Required=false)]
                public string ClusterType { get; set; }

                /// <summary>
                /// <para>The actual owner UID of the bound resource in cross-account scenarios.</para>
                /// 
                /// <b>Example:</b>
                /// <para>12xxxx</para>
                /// </summary>
                [NameInMap("entityUserId")]
                [Validation(Required=false)]
                public string EntityUserId { get; set; }

                /// <summary>
                /// <para>The VPC CIDR block.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10.12.0.1/16</para>
                /// </summary>
                [NameInMap("vpcCidr")]
                [Validation(Required=false)]
                public string VpcCidr { get; set; }

                /// <summary>
                /// <para>The VPC ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>vpc-2zegqpeyxplhtmdg70xnr</para>
                /// </summary>
                [NameInMap("vpcId")]
                [Validation(Required=false)]
                public string VpcId { get; set; }

            }

            /// <summary>
            /// <para>The umodel installation status in the container environment.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("csUmodelStatus")]
            [Validation(Required=false)]
            public bool? CsUmodelStatus { get; set; }

            /// <summary>
            /// <para>The entity group.</para>
            /// </summary>
            [NameInMap("entityGroup")]
            [Validation(Required=false)]
            public GetIntegrationPolicyResponseBodyPolicyEntityGroup EntityGroup { get; set; }
            public class GetIntegrationPolicyResponseBodyPolicyEntityGroup : TeaModel {
                /// <summary>
                /// <para>The description.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Access policy for production environment resources</para>
                /// </summary>
                [NameInMap("description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <para>The entity group ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>eg-b79f65d11fb94e779867cf937c3a3002</para>
                /// </summary>
                [NameInMap("entityGroupId")]
                [Validation(Required=false)]
                public string EntityGroupId { get; set; }

                /// <summary>
                /// <para>The entity group name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>prod-database</para>
                /// </summary>
                [NameInMap("entityGroupName")]
                [Validation(Required=false)]
                public string EntityGroupName { get; set; }

                /// <summary>
                /// <para>The entity rules.</para>
                /// </summary>
                [NameInMap("entityRules")]
                [Validation(Required=false)]
                public GetIntegrationPolicyResponseBodyPolicyEntityGroupEntityRules EntityRules { get; set; }
                public class GetIntegrationPolicyResponseBodyPolicyEntityGroupEntityRules : TeaModel {
                    /// <summary>
                    /// <para>The annotations.</para>
                    /// </summary>
                    [NameInMap("annotations")]
                    [Validation(Required=false)]
                    public List<GetIntegrationPolicyResponseBodyPolicyEntityGroupEntityRulesAnnotations> Annotations { get; set; }
                    public class GetIntegrationPolicyResponseBodyPolicyEntityGroupEntityRulesAnnotations : TeaModel {
                        /// <summary>
                        /// <para>The operation to perform.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>add</para>
                        /// </summary>
                        [NameInMap("op")]
                        [Validation(Required=false)]
                        public string Op { get; set; }

                        /// <summary>
                        /// <para>The tag key.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>use</para>
                        /// </summary>
                        [NameInMap("tagKey")]
                        [Validation(Required=false)]
                        public string TagKey { get; set; }

                        /// <summary>
                        /// <para>The tag values.</para>
                        /// </summary>
                        [NameInMap("tagValues")]
                        [Validation(Required=false)]
                        public List<string> TagValues { get; set; }

                    }

                    /// <summary>
                    /// <para>The list of entity types.</para>
                    /// </summary>
                    [NameInMap("entityTypes")]
                    [Validation(Required=false)]
                    public List<string> EntityTypes { get; set; }

                    /// <summary>
                    /// <para>The list of field rules.</para>
                    /// </summary>
                    [NameInMap("fieldRules")]
                    [Validation(Required=false)]
                    public List<GetIntegrationPolicyResponseBodyPolicyEntityGroupEntityRulesFieldRules> FieldRules { get; set; }
                    public class GetIntegrationPolicyResponseBodyPolicyEntityGroupEntityRulesFieldRules : TeaModel {
                        /// <summary>
                        /// <para>The unique identifier of the field.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>test</para>
                        /// </summary>
                        [NameInMap("fieldKey")]
                        [Validation(Required=false)]
                        public string FieldKey { get; set; }

                        /// <summary>
                        /// <para>The field values.</para>
                        /// </summary>
                        [NameInMap("fieldValues")]
                        [Validation(Required=false)]
                        public List<string> FieldValues { get; set; }

                        /// <summary>
                        /// <para>The operation to perform.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>add</para>
                        /// </summary>
                        [NameInMap("op")]
                        [Validation(Required=false)]
                        public string Op { get; set; }

                    }

                    /// <summary>
                    /// <para>The instance IDs.</para>
                    /// </summary>
                    [NameInMap("instanceIds")]
                    [Validation(Required=false)]
                    public List<string> InstanceIds { get; set; }

                    /// <summary>
                    /// <para>The IP match rule.</para>
                    /// </summary>
                    [NameInMap("ipMatchRule")]
                    [Validation(Required=false)]
                    public GetIntegrationPolicyResponseBodyPolicyEntityGroupEntityRulesIpMatchRule IpMatchRule { get; set; }
                    public class GetIntegrationPolicyResponseBodyPolicyEntityGroupEntityRulesIpMatchRule : TeaModel {
                        /// <summary>
                        /// <para>The IP CIDR block.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>10.10.0.1/16</para>
                        /// </summary>
                        [NameInMap("ipCidr")]
                        [Validation(Required=false)]
                        public string IpCidr { get; set; }

                        /// <summary>
                        /// <para>The key of the IP field.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>test-key</para>
                        /// </summary>
                        [NameInMap("ipFieldKey")]
                        [Validation(Required=false)]
                        public string IpFieldKey { get; set; }

                    }

                    /// <summary>
                    /// <para>The labels.</para>
                    /// </summary>
                    [NameInMap("labels")]
                    [Validation(Required=false)]
                    public List<GetIntegrationPolicyResponseBodyPolicyEntityGroupEntityRulesLabels> Labels { get; set; }
                    public class GetIntegrationPolicyResponseBodyPolicyEntityGroupEntityRulesLabels : TeaModel {
                        /// <summary>
                        /// <para>The operation to perform.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>add</para>
                        /// </summary>
                        [NameInMap("op")]
                        [Validation(Required=false)]
                        public string Op { get; set; }

                        /// <summary>
                        /// <para>The tag key of the instance.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>key1</para>
                        /// </summary>
                        [NameInMap("tagKey")]
                        [Validation(Required=false)]
                        public string TagKey { get; set; }

                        /// <summary>
                        /// <para>The list of tag values.</para>
                        /// </summary>
                        [NameInMap("tagValues")]
                        [Validation(Required=false)]
                        public List<string> TagValues { get; set; }

                    }

                    /// <summary>
                    /// <para>The list of region IDs.</para>
                    /// </summary>
                    [NameInMap("regionIds")]
                    [Validation(Required=false)]
                    public List<string> RegionIds { get; set; }

                    /// <summary>
                    /// <para>The resource group ID.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>rg-aek3aqsuvlv3yyq</para>
                    /// </summary>
                    [NameInMap("resourceGroupId")]
                    [Validation(Required=false)]
                    public string ResourceGroupId { get; set; }

                    /// <summary>
                    /// <para>The tag values.</para>
                    /// </summary>
                    [NameInMap("tags")]
                    [Validation(Required=false)]
                    public List<GetIntegrationPolicyResponseBodyPolicyEntityGroupEntityRulesTags> Tags { get; set; }
                    public class GetIntegrationPolicyResponseBodyPolicyEntityGroupEntityRulesTags : TeaModel {
                        /// <summary>
                        /// <para>The operation to perform.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>add</para>
                        /// </summary>
                        [NameInMap("op")]
                        [Validation(Required=false)]
                        public string Op { get; set; }

                        /// <summary>
                        /// <para>The tag key of the instance.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>key2</para>
                        /// </summary>
                        [NameInMap("tagKey")]
                        [Validation(Required=false)]
                        public string TagKey { get; set; }

                        /// <summary>
                        /// <para>The list of tag values.</para>
                        /// </summary>
                        [NameInMap("tagValues")]
                        [Validation(Required=false)]
                        public List<string> TagValues { get; set; }

                    }

                }

                /// <summary>
                /// <para>Used for queries.</para>
                /// 
                /// <b>Example:</b>
                /// <para>status: 200 AND totalTime &gt; 0.5</para>
                /// </summary>
                [NameInMap("query")]
                [Validation(Required=false)]
                public string Query { get; set; }

                /// <summary>
                /// <para>The region ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cn-heyuan</para>
                /// </summary>
                [NameInMap("regionId")]
                [Validation(Required=false)]
                public string RegionId { get; set; }

                /// <summary>
                /// <para>The user ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>u123456</para>
                /// </summary>
                [NameInMap("userId")]
                [Validation(Required=false)]
                public string UserId { get; set; }

                /// <summary>
                /// <para>The workspace.</para>
                /// 
                /// <b>Example:</b>
                /// <para>test-api</para>
                /// </summary>
                [NameInMap("workspace")]
                [Validation(Required=false)]
                public string Workspace { get; set; }

            }

            /// <summary>
            /// <para>The policy management information.</para>
            /// </summary>
            [NameInMap("managedInfo")]
            [Validation(Required=false)]
            public GetIntegrationPolicyResponseBodyPolicyManagedInfo ManagedInfo { get; set; }
            public class GetIntegrationPolicyResponseBodyPolicyManagedInfo : TeaModel {
                /// <summary>
                /// <para>The security group ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>sg-xxxxxx</para>
                /// </summary>
                [NameInMap("securityGroupId")]
                [Validation(Required=false)]
                public string SecurityGroupId { get; set; }

                /// <summary>
                /// <para>The vSwitch ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>vsw-xxxxxxxxx</para>
                /// </summary>
                [NameInMap("vswitchId")]
                [Validation(Required=false)]
                public string VswitchId { get; set; }

            }

            /// <summary>
            /// <para>The policy ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>policy-c9efed2b99c348d49e589c5f780fc074</para>
            /// </summary>
            [NameInMap("policyId")]
            [Validation(Required=false)]
            public string PolicyId { get; set; }

            /// <summary>
            /// <para>The policy name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ControlPolicy4DetailVportInfo</para>
            /// </summary>
            [NameInMap("policyName")]
            [Validation(Required=false)]
            public string PolicyName { get; set; }

            /// <summary>
            /// <para>The access policy type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>CS</para>
            /// </summary>
            [NameInMap("policyType")]
            [Validation(Required=false)]
            public string PolicyType { get; set; }

            /// <summary>
            /// <para>The region ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-heyuan</para>
            /// </summary>
            [NameInMap("regionId")]
            [Validation(Required=false)]
            public string RegionId { get; set; }

            /// <summary>
            /// <para>The resource group ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>rg-xxxxx</para>
            /// </summary>
            [NameInMap("resourceGroupId")]
            [Validation(Required=false)]
            public string ResourceGroupId { get; set; }

            /// <summary>
            /// <para>The tag key.</para>
            /// </summary>
            [NameInMap("tags")]
            [Validation(Required=false)]
            public List<GetIntegrationPolicyResponseBodyPolicyTags> Tags { get; set; }
            public class GetIntegrationPolicyResponseBodyPolicyTags : TeaModel {
                /// <summary>
                /// <para>The tag key.</para>
                /// 
                /// <b>Example:</b>
                /// <para>use</para>
                /// </summary>
                [NameInMap("key")]
                [Validation(Required=false)]
                public string Key { get; set; }

                /// <summary>
                /// <para>The tag value.</para>
                /// 
                /// <b>Example:</b>
                /// <para>db</para>
                /// </summary>
                [NameInMap("value")]
                [Validation(Required=false)]
                public string Value { get; set; }

            }

            /// <summary>
            /// <para>The user ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>u123456</para>
            /// </summary>
            [NameInMap("userId")]
            [Validation(Required=false)]
            public string UserId { get; set; }

            /// <summary>
            /// <para>The workspace.</para>
            /// 
            /// <b>Example:</b>
            /// <para>prometheus</para>
            /// </summary>
            [NameInMap("workspace")]
            [Validation(Required=false)]
            public string Workspace { get; set; }

        }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>0B9377D9-C56B-5C2E-A8A4-A01D6CC3F4B8</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
