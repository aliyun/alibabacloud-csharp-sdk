// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class UpdateServiceEndpointRequest : TeaModel {
        /// <summary>
        /// <para>The service endpoint configurations to be modified in this request. Submit the supported modifiable name, bound version, invocation authentication configuration, elastic policy, or public inbound switch based on the endpoint type. Router and hybrid ingress endpoints cannot be renamed. DEFAULT endpoints do not accept name or authentication configuration updates. When updating the elastic policy, you must specify both updateElasticity=true and clientToken.</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public UpdateServiceEndpointRequestBody Body { get; set; }
        public class UpdateServiceEndpointRequestBody : TeaModel {
            /// <summary>
            /// <para>If omitted, the original binding is retained. If specified, it must be an exact source version that has been successfully deployed for the agent. Otherwise, ServiceEndpointTargetNotReady is returned. When rebinding a DEFAULT service endpoint of the GATEWAY_API type, if the original gateway runtime instance is unavailable, ServiceEndpointTargetNotReady is also returned.</para>
            /// 
            /// <b>Example:</b>
            /// <para>v1</para>
            /// </summary>
            [NameInMap("agentVersion")]
            [Validation(Required=false)]
            public string AgentVersion { get; set; }

            /// <summary>
            /// <para>Updates the invocation authentication configuration saved for the service endpoint, specified by type. If omitted, the original configuration is retained. This field is prohibited for DEFAULT endpoints. For AGENT_VERSION-type endpoints of non-EDGE agents, the actual API key verification is determined by the current inbound authentication configuration of the agent. The management API for updating the service endpoint still uses AccessKey (AK) or Security Token Service (STS) authentication and Resource Access Management (RAM) authorization.</para>
            /// </summary>
            [NameInMap("authentication")]
            [Validation(Required=false)]
            public UpdateServiceEndpointRequestBodyAuthentication Authentication { get; set; }
            public class UpdateServiceEndpointRequestBodyAuthentication : TeaModel {
                /// <summary>
                /// <para>The saved invocation authentication type. Valid values: NONE indicates that the endpoint API key is not used. API_KEY indicates that the endpoint API key is used. For AGENT_VERSION-type endpoints of non-EDGE agents, the actual API key verification is determined by the current inbound authentication configuration of the agent and cannot be determined solely based on this field. You must provide type when passing authentication.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>API_KEY</para>
                /// </summary>
                [NameInMap("type")]
                [Validation(Required=false)]
                public string Type { get; set; }

            }

            /// <summary>
            /// <para>Accepted only when updateElasticity is set to true. Omitting a subfield indicates that the original value is retained. The basic minSandboxCount and maxSandboxCount must be submitted in pairs. dynamicPolicy.enabled and policies can be updated separately. If policies is passed, it replaces the entire list. To clear the list, you must ensure that the final dynamicPolicy.enabled is set to false. elasticityPolicy and dynamicPolicy do not accept null, and an empty patch is invalid. Only Router-type and DEFAULT service endpoints of the GATEWAY_API_WITH_VPC_INGRESS or GATEWAY_API_WITH_PUBLIC_INGRESS type support elasticity updates. The server merges, verifies, and saves the complete configuration, and does not backfill basic values with the current capacity. The final basic min and max values must be between 0 and 100. If the historical basic capacity exceeds the limit, you must submit valid basic min and max values at the same time even if you only modify the dynamic policy. Silent truncation is not allowed.</para>
            /// </summary>
            [NameInMap("elasticityPolicy")]
            [Validation(Required=false)]
            public UpdateServiceEndpointRequestBodyElasticityPolicy ElasticityPolicy { get; set; }
            public class UpdateServiceEndpointRequestBodyElasticityPolicy : TeaModel {
                /// <summary>
                /// <para>The dynamic policy configuration. Provide it in full during creation. If omitted during an update, the original configuration is retained. If passed, it is merged by field and does not accept null. The response returns the saved complete configuration. Historical configurations without dynamic policies are normalized to enabled=false and policies=[].</para>
                /// </summary>
                [NameInMap("dynamicPolicy")]
                [Validation(Required=false)]
                public UpdateServiceEndpointRequestBodyElasticityPolicyDynamicPolicy DynamicPolicy { get; set; }
                public class UpdateServiceEndpointRequestBodyElasticityPolicyDynamicPolicy : TeaModel {
                    /// <summary>
                    /// <para>Specifies whether to enable the dynamic policy. This field is required during creation. If omitted during an update, the original value is retained. Disabling it retains existing policies and restores the basic upper and lower limits. Re-enabling it triggers immediate calculation. When it is finally enabled, policies must not be empty.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("enabled")]
                    [Validation(Required=false)]
                    public bool? Enabled { get; set; }

                    /// <summary>
                    /// <para>The complete list of dynamic policies. This field is required during creation. If omitted during an update, the original list is retained. If passed, it replaces the entire list and is not merged by ID. To clear the list, you must ensure that the final enabled is set to false. Each item must be complete. Conditional requirements and cross-field constraints are verified by the server. The display order does not serve as priority.</para>
                    /// </summary>
                    [NameInMap("policies")]
                    [Validation(Required=false)]
                    public List<UpdateServiceEndpointRequestBodyElasticityPolicyDynamicPolicyPolicies> Policies { get; set; }
                    public class UpdateServiceEndpointRequestBodyElasticityPolicyDynamicPolicyPolicies : TeaModel {
                        /// <summary>
                        /// <para>The validity period end time. This field is required only when validity is set to range. The format is the same as startTime, the seconds are fixed at 00, and it must be later than startTime. The interval does not include the end time. Start and end times must be omitted for forever. Valid dates and cross-field constraints are verified by the console.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>2026-12-01T00:00:00</para>
                        /// </summary>
                        [NameInMap("endTime")]
                        [Validation(Required=false)]
                        public string EndTime { get; set; }

                        /// <summary>
                        /// <para>The policy identifier. This field is required and must be unique and stable within the endpoint. It is generated by the frontend when added, and retained during editing and retries.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>policy-weekday</para>
                        /// </summary>
                        [NameInMap("id")]
                        [Validation(Required=false)]
                        public string Id { get; set; }

                        /// <summary>
                        /// <para>The policy priority. This field is required. Valid values: 5 for regular priority and 10 for high priority. The default selection for a new policy is regular. You must explicitly carry it during submission, and no API default value is set. When the final dynamicPolicy.enabled is set to true, the validity periods of high-priority policies must not overlap. End-to-end connection is allowed, and long-term high priority can overlap with other high priorities. When disabled, overlapping drafts can be saved, and the final configuration is verified when re-enabled. The validity of other fields and trigger conflicts within the policy are always verified. priority must be explicitly provided.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>5</para>
                        /// </summary>
                        [NameInMap("priority")]
                        [Validation(Required=false)]
                        public int? Priority { get; set; }

                        /// <summary>
                        /// <para>The repeat cycle. This field is required. Valid values: daily, weekly, and monthly. Submit only the fields corresponding to the specified cycle.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>weekly</para>
                        /// </summary>
                        [NameInMap("repeat")]
                        [Validation(Required=false)]
                        public string Repeat { get; set; }

                        /// <summary>
                        /// <para>The validity period start time. This field is required only when validity is set to range. Format: YYYY-MM-DDTHH:mm:ss in the policy time zone, without a time zone offset, and the seconds are fixed at 00. The interval includes the start time. Editing retains the existing past start time and does not reject updates or retries because it is earlier than the current time.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>2026-11-01T00:00:00</para>
                        /// </summary>
                        [NameInMap("startTime")]
                        [Validation(Required=false)]
                        public string StartTime { get; set; }

                        /// <summary>
                        /// <para>The cycle trigger time points. This field is required and must not be empty. Each item must be complete. The day of the week or day of the month is configured independently for each item. Within the same policy, daily conflicts occur when the time is the same. weekly and monthly conflicts occur only when the time is the same and the date sets intersect. This is verified by the console.</para>
                        /// </summary>
                        [NameInMap("timePoints")]
                        [Validation(Required=false)]
                        public List<UpdateServiceEndpointRequestBodyElasticityPolicyDynamicPolicyPoliciesTimePoints> TimePoints { get; set; }
                        public class UpdateServiceEndpointRequestBodyElasticityPolicyDynamicPolicyPoliciesTimePoints : TeaModel {
                            /// <summary>
                            /// <para>The target maximum number of instances. This field is required. Valid values: 1 to 100.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>5</para>
                            /// </summary>
                            [NameInMap("maxInstances")]
                            [Validation(Required=false)]
                            public int? MaxInstances { get; set; }

                            /// <summary>
                            /// <para>The target minimum number of instances. This field is required. Valid values: 0 to 100. The value must not be greater than maxInstances in the same item.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>1</para>
                            /// </summary>
                            [NameInMap("minInstances")]
                            [Validation(Required=false)]
                            public int? MinInstances { get; set; }

                            /// <summary>
                            /// <para>The list of days of the month. This field is required only for each trigger point of monthly. It must not be empty and must be deduplicated. Valid values: integers from 1 to 31. Each row is selected independently. Dates that do not exist in the month do not trigger and are not postponed to the end of the month. This field must be omitted for other cycles.</para>
                            /// </summary>
                            [NameInMap("monthDays")]
                            [Validation(Required=false)]
                            public List<int?> MonthDays { get; set; }

                            /// <summary>
                            /// <para>The trigger time. This field is required. Format: HH:mm:ss. It is interpreted in the time zone of the policy, accurate to the minute, and the seconds are fixed at 00.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>09:00:00</para>
                            /// </summary>
                            [NameInMap("time")]
                            [Validation(Required=false)]
                            public string Time { get; set; }

                            /// <summary>
                            /// <para>The list of days of the week. This field is required only for each trigger point of weekly. It must not be empty and must be deduplicated. Valid values: integers from 1 to 7, where 1 represents Monday and 7 represents Sunday. Each row is selected independently. This field must be omitted for other cycles.</para>
                            /// </summary>
                            [NameInMap("weekdays")]
                            [Validation(Required=false)]
                            public List<int?> Weekdays { get; set; }

                        }

                        /// <summary>
                        /// <para>The policy time zone. This field is required and must be a valid IANA time zone. All dates and times in this policy are interpreted in this time zone.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>Asia/Shanghai</para>
                        /// </summary>
                        [NameInMap("timeZone")]
                        [Validation(Required=false)]
                        public string TimeZone { get; set; }

                        /// <summary>
                        /// <para>The policy validity period type. This field is required. Valid values: forever for long-term validity and range for short-term validity. After expiration, the policy and its trigger results exit the current calculation, and the remaining policies are recalculated. If no candidates exist, the basic values are restored, and the saved configurations are not automatically deleted.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>range</para>
                        /// </summary>
                        [NameInMap("validity")]
                        [Validation(Required=false)]
                        public string Validity { get; set; }

                    }

                }

                /// <summary>
                /// <para>Specifies whether to enable the overall auto-elasticity mode. This field is independent of dynamicPolicy.enabled. If omitted during an update, the original value is retained.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("enabled")]
                [Validation(Required=false)]
                public bool? Enabled { get; set; }

                /// <summary>
                /// <para>The saved basic maximum number of instances. Valid values: 0 to 100. The value must not be less than minSandboxCount. The basic upper and lower limits are used when dynamic scaling is disabled or no candidates exist.</para>
                /// 
                /// <b>Example:</b>
                /// <para>5</para>
                /// </summary>
                [NameInMap("maxSandboxCount")]
                [Validation(Required=false)]
                public int? MaxSandboxCount { get; set; }

                /// <summary>
                /// <para>The minimum number of idle sessions. It must be a non-negative integer. Specify this field when explicitly creating a waterline policy. The default value for a new form is 1, and the default value for legacy requests is 0. If omitted during an update, the original value is retained. A value of 0 disables extra reservation, and the previous value is retained during scheduled periods. When the waterline takes effect, it must not exceed the maximum number of instances multiplied by the number of sessions per instance of the bound version. The waterline cannot be enabled when there is only one session per instance.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2</para>
                /// </summary>
                [NameInMap("minIdleSessions")]
                [Validation(Required=false)]
                public int? MinIdleSessions { get; set; }

                /// <summary>
                /// <para>The saved basic minimum number of instances. Valid values: 0 to 100. The value must not be greater than maxSandboxCount. It must be submitted in pairs with maxSandboxCount during an update. If both are omitted, the original values are retained. It does not override dynamic results when dynamic candidates exist.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("minSandboxCount")]
                [Validation(Required=false)]
                public int? MinSandboxCount { get; set; }

                /// <summary>
                /// <para>The elasticity type of the endpoint. Valid values: SESSION_WATERLINE supplements the capacity based on the number of idle sessions. SCHEDULED uses enabled and non-empty scheduled rules. When updating by passing only the mode, the scheduled switch is toggled synchronously. If both are passed, they must be consistent. Legacy requests can still toggle through dynamicPolicy.</para>
                /// 
                /// <b>Example:</b>
                /// <para>SESSION_WATERLINE</para>
                /// </summary>
                [NameInMap("scalingMode")]
                [Validation(Required=false)]
                public string ScalingMode { get; set; }

            }

            /// <summary>
            /// <para>Used to modify existing named endpoints that support renaming. If omitted, the original name is retained. Router and hybrid ingress endpoints do not support renaming. You can only omit this field or pass the original name. This field is prohibited for DEFAULT endpoints.</para>
            /// 
            /// <b>Example:</b>
            /// <para>production</para>
            /// </summary>
            [NameInMap("name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>Specifies whether to enable public inbound access for the service endpoint. If omitted, the original value is retained. If set to true or false, the value is replaced. An explicit null or non-Boolean value returns InvalidParameter, and no restore inheritance semantics are provided. Modifying only this field triggers only an ingress revision and does not redeploy the runtime instance. Whether public network access is actually enabled is also subject to the public inbound limit of the workspace. For more information, see effectivePublicAccessEnabled in the response.</para>
            /// </summary>
            [NameInMap("publicAccessEnabled")]
            [Validation(Required=false)]
            public bool? PublicAccessEnabled { get; set; }

            /// <summary>
            /// <para>Specifies whether to explicitly update the elasticity configuration in this request. If omitted or set to false, the elasticityPolicy carried in this request is ignored, and the saved configuration is retained. If set to true, you must carry a valid and non-empty elasticityPolicy patch and clientToken. This field is not persisted, returned, or passed through to the resource manager (RM), and no default value is set. Omit this field during normal editing and version rebinding.</para>
            /// </summary>
            [NameInMap("updateElasticity")]
            [Validation(Required=false)]
            public bool? UpdateElasticity { get; set; }

        }

        /// <summary>
        /// <para>The idempotent request token. This field is required when updateElasticity is set to true and is verified by the server. Reuse the token and the original request for the same retry. Use a new token if the logical content changes. Different content with the same token returns InvalidParameter. The token must be 1 to 128 characters in length and can contain letters, digits, periods (.), underscores (_), colons (:), and hyphens (-). The scope is the tenant and workspace. The receipt is retained for 7 days from the time of successful acceptance. Replays do not renew the period. After expiration, it is re-verified as a new submission.</para>
        /// 
        /// <b>Example:</b>
        /// <para>550e8400-e29b-41d4-a716-446655440000</para>
        /// </summary>
        [NameInMap("clientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

    }

}
