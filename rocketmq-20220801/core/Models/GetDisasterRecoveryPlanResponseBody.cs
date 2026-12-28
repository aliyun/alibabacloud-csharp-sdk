// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.RocketMQ20220801.Models
{
    public class GetDisasterRecoveryPlanResponseBody : TeaModel {
        /// <summary>
        /// <para>The details of the access denial. This parameter is returned only when user access is denied due to lack of RAM permissions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;AuthAction&quot;:&quot;rocketmq:GetDisasterRecoveryPlan&quot;,&quot;AuthPrincipalType&quot;:&quot;SubUser&quot;,&quot;NoPermissionType&quot;:&quot;ImplicitDeny&quot;,&quot;PolicyType&quot;:&quot;AccountLevelIdentityBasedPolicy&quot;}</para>
        /// </summary>
        [NameInMap("accessDeniedDetail")]
        [Validation(Required=false)]
        public string AccessDeniedDetail { get; set; }

        /// <summary>
        /// <para>The error code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The response data.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public GetDisasterRecoveryPlanResponseBodyData Data { get; set; }
        public class GetDisasterRecoveryPlanResponseBodyData : TeaModel {
            /// <summary>
            /// <para>Specifies whether automatic synchronization of consumer offsets is enabled.</para>
            /// <remarks>
            /// <para>This parameter takes effect only when consumer offset synchronization is enabled, which means the <c>syncCheckpointEnabled</c> field is set to true.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("autoSyncCheckpoint")]
            [Validation(Required=false)]
            public bool? AutoSyncCheckpoint { get; set; }

            /// <term><b>Obsolete</b></term>
            /// 
            /// <summary>
            /// <para>The creation time. The format is YYYY-MM-DD HH:mm:ss.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2022-08-01 20:05:50</para>
            /// </summary>
            [NameInMap("createTime")]
            [Validation(Required=false)]
            [Obsolete]
            public string CreateTime { get; set; }

            /// <summary>
            /// <para>The creation timestamp.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1794467522889</para>
            /// </summary>
            [NameInMap("createTimestamp")]
            [Validation(Required=false)]
            public long? CreateTimestamp { get; set; }

            /// <summary>
            /// <para>The extended information.</para>
            /// </summary>
            [NameInMap("extInfo")]
            [Validation(Required=false)]
            public Dictionary<string, string> ExtInfo { get; set; }

            /// <summary>
            /// <para>The instances that participate in the backup plan.</para>
            /// </summary>
            [NameInMap("instances")]
            [Validation(Required=false)]
            public List<GetDisasterRecoveryPlanResponseBodyDataInstances> Instances { get; set; }
            public class GetDisasterRecoveryPlanResponseBodyDataInstances : TeaModel {
                /// <summary>
                /// <para>The authentication method.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ACL_AUTH</para>
                /// </summary>
                [NameInMap("authType")]
                [Validation(Required=false)]
                public string AuthType { get; set; }

                /// <summary>
                /// <para>The ID of the consumer group, which is used to pull messages from the source instance.</para>
                /// 
                /// <b>Example:</b>
                /// <para>GID_DS_XXX_YYY</para>
                /// </summary>
                [NameInMap("consumerGroupId")]
                [Validation(Required=false)]
                public string ConsumerGroupId { get; set; }

                /// <summary>
                /// <para>The endpoint.</para>
                /// 
                /// <b>Example:</b>
                /// <para>rmq-cn-20p36ja4m0y-vpc.cn-hangzhou.rmq.aliyuncs.com:8080</para>
                /// </summary>
                [NameInMap("endpointUrl")]
                [Validation(Required=false)]
                public string EndpointUrl { get; set; }

                /// <summary>
                /// <para>The instance ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>rmq-cn-gpz3qtcdxxx</para>
                /// </summary>
                [NameInMap("instanceId")]
                [Validation(Required=false)]
                public string InstanceId { get; set; }

                /// <summary>
                /// <para>The role of the instance.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ACTIVE</para>
                /// </summary>
                [NameInMap("instanceRole")]
                [Validation(Required=false)]
                public string InstanceRole { get; set; }

                /// <summary>
                /// <para>The type of the instance.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ALIYUN_ROCKETMQ</para>
                /// </summary>
                [NameInMap("instanceType")]
                [Validation(Required=false)]
                public string InstanceType { get; set; }

                /// <summary>
                /// <para>The message filtering properties.</para>
                /// </summary>
                [NameInMap("messageProperty")]
                [Validation(Required=false)]
                public GetDisasterRecoveryPlanResponseBodyDataInstancesMessageProperty MessageProperty { get; set; }
                public class GetDisasterRecoveryPlanResponseBodyDataInstancesMessageProperty : TeaModel {
                    /// <summary>
                    /// <para>The property key.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>aaa</para>
                    /// </summary>
                    [NameInMap("propertyKey")]
                    [Validation(Required=false)]
                    public string PropertyKey { get; set; }

                    /// <summary>
                    /// <para>The property value.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>bbb</para>
                    /// </summary>
                    [NameInMap("propertyValue")]
                    [Validation(Required=false)]
                    public string PropertyValue { get; set; }

                }

                /// <summary>
                /// <para>The network type.</para>
                /// 
                /// <b>Example:</b>
                /// <para>TCP_INTERNET</para>
                /// </summary>
                [NameInMap("networkType")]
                [Validation(Required=false)]
                public string NetworkType { get; set; }

                /// <summary>
                /// <para>The password for authentication.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Demo@123456</para>
                /// </summary>
                [NameInMap("password")]
                [Validation(Required=false)]
                public string Password { get; set; }

                /// <summary>
                /// <para>The region where the instance is deployed.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cn-shanghai</para>
                /// </summary>
                [NameInMap("regionId")]
                [Validation(Required=false)]
                public string RegionId { get; set; }

                /// <summary>
                /// <para>The ID of the security group.</para>
                /// 
                /// <b>Example:</b>
                /// <para>sg-bp17hpmgz9******</para>
                /// </summary>
                [NameInMap("securityGroupId")]
                [Validation(Required=false)]
                public string SecurityGroupId { get; set; }

                /// <summary>
                /// <para>The username for authentication.</para>
                /// 
                /// <b>Example:</b>
                /// <para>demouser</para>
                /// </summary>
                [NameInMap("username")]
                [Validation(Required=false)]
                public string Username { get; set; }

                /// <summary>
                /// <para>The ID of the vSwitch.</para>
                /// 
                /// <b>Example:</b>
                /// <para>vsw-uf6gwtbn6etadpv******</para>
                /// </summary>
                [NameInMap("vSwitchId")]
                [Validation(Required=false)]
                public string VSwitchId { get; set; }

                /// <summary>
                /// <para>VPC ID</para>
                /// 
                /// <b>Example:</b>
                /// <para>vpc-wz9qt50xhtj9krb******</para>
                /// </summary>
                [NameInMap("vpcId")]
                [Validation(Required=false)]
                public string VpcId { get; set; }

            }

            /// <summary>
            /// <para>The description of the plan.</para>
            /// 
            /// <b>Example:</b>
            /// <para>This is a sample plan</para>
            /// </summary>
            [NameInMap("planDesc")]
            [Validation(Required=false)]
            public string PlanDesc { get; set; }

            /// <summary>
            /// <para>The ID of the plan.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1300000016</para>
            /// </summary>
            [NameInMap("planId")]
            [Validation(Required=false)]
            public long? PlanId { get; set; }

            /// <summary>
            /// <para>The name of the plan.</para>
            /// 
            /// <b>Example:</b>
            /// <para>demo-plan</para>
            /// </summary>
            [NameInMap("planName")]
            [Validation(Required=false)]
            public string PlanName { get; set; }

            /// <summary>
            /// <para>The status of the plan. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>CREATED: created.</description></item>
            /// <item><description>RUNNING: running.</description></item>
            /// <item><description>DELETED: deleted.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>RUNNING</para>
            /// </summary>
            [NameInMap("planStatus")]
            [Validation(Required=false)]
            public string PlanStatus { get; set; }

            /// <summary>
            /// <para>The type of the plan. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>ACTIVE_PASSIVE: one-way backup.</description></item>
            /// <item><description>ACTIVE_ACTIVE: two-way backup.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>ACTIVE_PASSIVE</para>
            /// </summary>
            [NameInMap("planType")]
            [Validation(Required=false)]
            public string PlanType { get; set; }

            /// <summary>
            /// <para>Specifies whether consumer offset synchronization is enabled.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("syncCheckpointEnabled")]
            [Validation(Required=false)]
            public bool? SyncCheckpointEnabled { get; set; }

            /// <term><b>Obsolete</b></term>
            /// 
            /// <summary>
            /// <para>The update time. The format is YYYY-MM-DD HH:mm:ss.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2022-08-01 20:05:50</para>
            /// </summary>
            [NameInMap("updateTime")]
            [Validation(Required=false)]
            [Obsolete]
            public string UpdateTime { get; set; }

            /// <summary>
            /// <para>The update timestamp.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1794467522889</para>
            /// </summary>
            [NameInMap("updateTimestamp")]
            [Validation(Required=false)]
            public long? UpdateTimestamp { get; set; }

        }

        /// <summary>
        /// <para>The dynamic error code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>InstanceId</para>
        /// </summary>
        [NameInMap("dynamicCode")]
        [Validation(Required=false)]
        public string DynamicCode { get; set; }

        /// <summary>
        /// <para>The dynamic error message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>instanceId</para>
        /// </summary>
        [NameInMap("dynamicMessage")]
        [Validation(Required=false)]
        public string DynamicMessage { get; set; }

        /// <summary>
        /// <para>The HTTP status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("httpStatusCode")]
        [Validation(Required=false)]
        public int? HttpStatusCode { get; set; }

        /// <summary>
        /// <para>The error message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Sample error: Access denied</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7358418D-83BD-507A-8079-611C63E0xxx</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
