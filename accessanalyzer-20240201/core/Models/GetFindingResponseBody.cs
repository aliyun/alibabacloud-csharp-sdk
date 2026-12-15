// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AccessAnalyzer20240201.Models
{
    public class GetFindingResponseBody : TeaModel {
        /// <summary>
        /// <para>The finding information.</para>
        /// </summary>
        [NameInMap("Finding")]
        [Validation(Required=false)]
        public GetFindingResponseBodyFinding Finding { get; set; }
        public class GetFindingResponseBodyFinding : TeaModel {
            /// <summary>
            /// <para>The time when the resource was last analyzed. The time is in ISO 8601 format and the UTC time zone.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-05-18T10:35:36Z</para>
            /// </summary>
            [NameInMap("AnalyzedTime")]
            [Validation(Required=false)]
            public string AnalyzedTime { get; set; }

            /// <summary>
            /// <para>The time when the finding for the resource was created. The time is in ISO 8601 format and the UTC time zone.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-05-18T10:35:36Z</para>
            /// </summary>
            [NameInMap("CreatedTime")]
            [Validation(Required=false)]
            public string CreatedTime { get; set; }

            /// <summary>
            /// <para>The error message during the analysis process. The value is null if no error occurs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ACCESS_DENIED</para>
            /// </summary>
            [NameInMap("Error")]
            [Validation(Required=false)]
            public string Error { get; set; }

            /// <summary>
            /// <para>The finding details.</para>
            /// </summary>
            [NameInMap("FindingDetail")]
            [Validation(Required=false)]
            public GetFindingResponseBodyFindingFindingDetail FindingDetail { get; set; }
            public class GetFindingResponseBodyFindingFindingDetail : TeaModel {
                /// <summary>
                /// <para>The details of the external access analysis type.</para>
                /// </summary>
                [NameInMap("ExternalAccessDetail")]
                [Validation(Required=false)]
                public GetFindingResponseBodyFindingFindingDetailExternalAccessDetail ExternalAccessDetail { get; set; }
                public class GetFindingResponseBodyFindingFindingDetailExternalAccessDetail : TeaModel {
                    /// <summary>
                    /// <para>The list of actions that external principals are allowed to perform.</para>
                    /// </summary>
                    [NameInMap("Action")]
                    [Validation(Required=false)]
                    public List<string> Action { get; set; }

                    /// <summary>
                    /// <para>The condition key-value pairs that restrict the actions external principals are allowed to perform.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>{&quot;acs:SourceIp&quot;:&quot;127.0.0.1/24&quot;}</para>
                    /// </summary>
                    [NameInMap("Condition")]
                    [Validation(Required=false)]
                    public Dictionary<string, string> Condition { get; set; }

                    /// <summary>
                    /// <para>Indicates whether the resource is publicly accessible.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("IsPublic")]
                    [Validation(Required=false)]
                    public bool? IsPublic { get; set; }

                    /// <summary>
                    /// <para>The information about the authorized external principals.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>{&quot;RAM&quot;:&quot;*&quot;}</para>
                    /// </summary>
                    [NameInMap("Principal")]
                    [Validation(Required=false)]
                    public Dictionary<string, string> Principal { get; set; }

                    /// <summary>
                    /// <para>The list of details about the sharing sources that allow external access.</para>
                    /// </summary>
                    [NameInMap("Sources")]
                    [Validation(Required=false)]
                    public List<GetFindingResponseBodyFindingFindingDetailExternalAccessDetailSources> Sources { get; set; }
                    public class GetFindingResponseBodyFindingFindingDetailExternalAccessDetailSources : TeaModel {
                        /// <summary>
                        /// <para>The details of the external access source.</para>
                        /// </summary>
                        [NameInMap("Detail")]
                        [Validation(Required=false)]
                        public GetFindingResponseBodyFindingFindingDetailExternalAccessDetailSourcesDetail Detail { get; set; }
                        public class GetFindingResponseBodyFindingFindingDetailExternalAccessDetailSourcesDetail : TeaModel {
                            /// <summary>
                            /// <para>The details of the Object Storage Service (OSS) access point.</para>
                            /// </summary>
                            [NameInMap("AccessPointDetail")]
                            [Validation(Required=false)]
                            public GetFindingResponseBodyFindingFindingDetailExternalAccessDetailSourcesDetailAccessPointDetail AccessPointDetail { get; set; }
                            public class GetFindingResponseBodyFindingFindingDetailExternalAccessDetailSourcesDetailAccessPointDetail : TeaModel {
                                /// <summary>
                                /// <para>The ARN of the OSS access point. This field is populated when Type is set to ACCESS_POINT.</para>
                                /// 
                                /// <b>Example:</b>
                                /// <para>acs:oss:oss-cn-hangzhou:1234567890:accesspoint/my-ap</para>
                                /// </summary>
                                [NameInMap("AccessPointArn")]
                                [Validation(Required=false)]
                                public string AccessPointArn { get; set; }

                            }

                            /// <summary>
                            /// <para>The ACL type. This field is populated when Type is set to BUCKET_ACL.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>PUBLIC_READ</para>
                            /// </summary>
                            [NameInMap("AclDetail")]
                            [Validation(Required=false)]
                            public string AclDetail { get; set; }

                        }

                        /// <summary>
                        /// <para>The type of the external access source.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>BUCKET_ACL</para>
                        /// </summary>
                        [NameInMap("Type")]
                        [Validation(Required=false)]
                        public string Type { get; set; }

                    }

                }

                /// <summary>
                /// <para>The details of the inactive role type.</para>
                /// </summary>
                [NameInMap("InactiveRoleDetail")]
                [Validation(Required=false)]
                public GetFindingResponseBodyFindingFindingDetailInactiveRoleDetail InactiveRoleDetail { get; set; }
                public class GetFindingResponseBodyFindingFindingDetailInactiveRoleDetail : TeaModel {
                    /// <summary>
                    /// <para>The identity details.</para>
                    /// </summary>
                    [NameInMap("IdentityDetail")]
                    [Validation(Required=false)]
                    public GetFindingResponseBodyFindingFindingDetailInactiveRoleDetailIdentityDetail IdentityDetail { get; set; }
                    public class GetFindingResponseBodyFindingFindingDetailInactiveRoleDetailIdentityDetail : TeaModel {
                        /// <summary>
                        /// <para>The time when the identity (RAM user or role) was created. The time is in ISO 8601 format and the UTC time zone.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>2023-06-01T10:00:00Z</para>
                        /// </summary>
                        [NameInMap("CreatedTime")]
                        [Validation(Required=false)]
                        public string CreatedTime { get; set; }

                        /// <summary>
                        /// <para>The unique ID of the identity.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>28877424550******</para>
                        /// </summary>
                        [NameInMap("Id")]
                        [Validation(Required=false)]
                        public string Id { get; set; }

                        /// <summary>
                        /// <para>The time when the identity was last active. The time is in ISO 8601 format and the UTC time zone.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>2024-01-20T15:30:00Z</para>
                        /// </summary>
                        [NameInMap("LastActiveTime")]
                        [Validation(Required=false)]
                        public string LastActiveTime { get; set; }

                    }

                    /// <summary>
                    /// <para>The list of details about the services accessible to the RAM identity.</para>
                    /// </summary>
                    [NameInMap("ServiceDetails")]
                    [Validation(Required=false)]
                    public List<GetFindingResponseBodyFindingFindingDetailInactiveRoleDetailServiceDetails> ServiceDetails { get; set; }
                    public class GetFindingResponseBodyFindingFindingDetailInactiveRoleDetailServiceDetails : TeaModel {
                        /// <summary>
                        /// <para>The list of details about the actions accessible to the RAM identity under the service.</para>
                        /// </summary>
                        [NameInMap("ActionDetails")]
                        [Validation(Required=false)]
                        public List<GetFindingResponseBodyFindingFindingDetailInactiveRoleDetailServiceDetailsActionDetails> ActionDetails { get; set; }
                        public class GetFindingResponseBodyFindingFindingDetailInactiveRoleDetailServiceDetailsActionDetails : TeaModel {
                            /// <summary>
                            /// <para>The action information of the cloud service.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>oss:GetObject</para>
                            /// </summary>
                            [NameInMap("ActionName")]
                            [Validation(Required=false)]
                            public string ActionName { get; set; }

                            /// <summary>
                            /// <para>Indicates whether the action is a privileged action.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>true</para>
                            /// </summary>
                            [NameInMap("IsPrivilege")]
                            [Validation(Required=false)]
                            public bool? IsPrivilege { get; set; }

                            /// <summary>
                            /// <para>The date and time when the RAM identity last attempted to access the action. The time is in ISO 8601 format and the UTC time zone.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>2024-01-10T09:00:00Z</para>
                            /// </summary>
                            [NameInMap("LastAccessedTime")]
                            [Validation(Required=false)]
                            public string LastAccessedTime { get; set; }

                        }

                        /// <summary>
                        /// <para>The number of actions accessible to and accessed by the RAM identity under the service.</para>
                        /// </summary>
                        [NameInMap("ActionSummary")]
                        [Validation(Required=false)]
                        public GetFindingResponseBodyFindingFindingDetailInactiveRoleDetailServiceDetailsActionSummary ActionSummary { get; set; }
                        public class GetFindingResponseBodyFindingFindingDetailInactiveRoleDetailServiceDetailsActionSummary : TeaModel {
                            /// <summary>
                            /// <para>The number of actions accessed by the RAM identity under the service within the calculation period.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>5</para>
                            /// </summary>
                            [NameInMap("Accessed")]
                            [Validation(Required=false)]
                            public int? Accessed { get; set; }

                            /// <summary>
                            /// <para>The number of actions accessible to the RAM identity under the service.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>20</para>
                            /// </summary>
                            [NameInMap("Granted")]
                            [Validation(Required=false)]
                            public int? Granted { get; set; }

                        }

                        /// <summary>
                        /// <para>The date and time when the RAM identity last attempted to access the service. The time is in ISO 8601 format and the UTC time zone.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>2024-01-15T12:00:00Z</para>
                        /// </summary>
                        [NameInMap("LastAccessedTime")]
                        [Validation(Required=false)]
                        public string LastAccessedTime { get; set; }

                        /// <summary>
                        /// <para>The RAM code of the cloud service.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>ram</para>
                        /// </summary>
                        [NameInMap("RAMCode")]
                        [Validation(Required=false)]
                        public string RAMCode { get; set; }

                        /// <summary>
                        /// <para>The list of associated cloud service codes.</para>
                        /// </summary>
                        [NameInMap("ServiceCodes")]
                        [Validation(Required=false)]
                        public List<string> ServiceCodes { get; set; }

                    }

                    /// <summary>
                    /// <para>The number of services accessible to and accessed by the RAM identity.</para>
                    /// </summary>
                    [NameInMap("ServiceSummary")]
                    [Validation(Required=false)]
                    public GetFindingResponseBodyFindingFindingDetailInactiveRoleDetailServiceSummary ServiceSummary { get; set; }
                    public class GetFindingResponseBodyFindingFindingDetailInactiveRoleDetailServiceSummary : TeaModel {
                        /// <summary>
                        /// <para>The number of cloud services accessed by the RAM identity within the calculation period.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>3</para>
                        /// </summary>
                        [NameInMap("Accessed")]
                        [Validation(Required=false)]
                        public int? Accessed { get; set; }

                        /// <summary>
                        /// <para>The number of cloud services accessible to the RAM identity.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>10</para>
                        /// </summary>
                        [NameInMap("Granted")]
                        [Validation(Required=false)]
                        public int? Granted { get; set; }

                    }

                }

                /// <summary>
                /// <para>The details of the inactive user type.</para>
                /// </summary>
                [NameInMap("InactiveUserDetail")]
                [Validation(Required=false)]
                public GetFindingResponseBodyFindingFindingDetailInactiveUserDetail InactiveUserDetail { get; set; }
                public class GetFindingResponseBodyFindingFindingDetailInactiveUserDetail : TeaModel {
                    /// <summary>
                    /// <para>The identity details.</para>
                    /// </summary>
                    [NameInMap("IdentityDetail")]
                    [Validation(Required=false)]
                    public GetFindingResponseBodyFindingFindingDetailInactiveUserDetailIdentityDetail IdentityDetail { get; set; }
                    public class GetFindingResponseBodyFindingFindingDetailInactiveUserDetailIdentityDetail : TeaModel {
                        /// <summary>
                        /// <para>The time when the identity (RAM user or role) was created. The time is in ISO 8601 format and the UTC time zone.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>2023-06-01T10:00:00Z</para>
                        /// </summary>
                        [NameInMap("CreatedTime")]
                        [Validation(Required=false)]
                        public string CreatedTime { get; set; }

                        /// <summary>
                        /// <para>The unique ID of the identity.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>28877424550****</para>
                        /// </summary>
                        [NameInMap("Id")]
                        [Validation(Required=false)]
                        public string Id { get; set; }

                        /// <summary>
                        /// <para>The time when the identity was last active. The time is in ISO 8601 format and the UTC time zone.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>2024-01-20T15:30:00Z</para>
                        /// </summary>
                        [NameInMap("LastActiveTime")]
                        [Validation(Required=false)]
                        public string LastActiveTime { get; set; }

                    }

                    /// <summary>
                    /// <para>The list of details about the services accessible to the RAM identity.</para>
                    /// </summary>
                    [NameInMap("ServiceDetails")]
                    [Validation(Required=false)]
                    public List<GetFindingResponseBodyFindingFindingDetailInactiveUserDetailServiceDetails> ServiceDetails { get; set; }
                    public class GetFindingResponseBodyFindingFindingDetailInactiveUserDetailServiceDetails : TeaModel {
                        /// <summary>
                        /// <para>The list of details about the actions accessible to the RAM identity under the service.</para>
                        /// </summary>
                        [NameInMap("ActionDetails")]
                        [Validation(Required=false)]
                        public List<GetFindingResponseBodyFindingFindingDetailInactiveUserDetailServiceDetailsActionDetails> ActionDetails { get; set; }
                        public class GetFindingResponseBodyFindingFindingDetailInactiveUserDetailServiceDetailsActionDetails : TeaModel {
                            /// <summary>
                            /// <para>The action information of the cloud service.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>oss:GetObject</para>
                            /// </summary>
                            [NameInMap("ActionName")]
                            [Validation(Required=false)]
                            public string ActionName { get; set; }

                            /// <summary>
                            /// <para>Indicates whether the action is a privileged action.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>true</para>
                            /// </summary>
                            [NameInMap("IsPrivilege")]
                            [Validation(Required=false)]
                            public bool? IsPrivilege { get; set; }

                            /// <summary>
                            /// <para>The date and time when the RAM identity last attempted to access the action. The time is in ISO 8601 format and the UTC time zone.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>2024-01-10T09:00:00Z</para>
                            /// </summary>
                            [NameInMap("LastAccessedTime")]
                            [Validation(Required=false)]
                            public string LastAccessedTime { get; set; }

                        }

                        /// <summary>
                        /// <para>The number of actions accessible to and accessed by the RAM identity under the service.</para>
                        /// </summary>
                        [NameInMap("ActionSummary")]
                        [Validation(Required=false)]
                        public GetFindingResponseBodyFindingFindingDetailInactiveUserDetailServiceDetailsActionSummary ActionSummary { get; set; }
                        public class GetFindingResponseBodyFindingFindingDetailInactiveUserDetailServiceDetailsActionSummary : TeaModel {
                            /// <summary>
                            /// <para>The number of actions accessed by the RAM identity under the service within the calculation period.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>5</para>
                            /// </summary>
                            [NameInMap("Accessed")]
                            [Validation(Required=false)]
                            public int? Accessed { get; set; }

                            /// <summary>
                            /// <para>The number of actions accessible to the RAM identity under the service.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>20</para>
                            /// </summary>
                            [NameInMap("Granted")]
                            [Validation(Required=false)]
                            public int? Granted { get; set; }

                        }

                        /// <summary>
                        /// <para>The date and time when the RAM identity last attempted to access the service. The time is in ISO 8601 format and the UTC time zone.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>2024-01-15T12:00:00Z</para>
                        /// </summary>
                        [NameInMap("LastAccessedTime")]
                        [Validation(Required=false)]
                        public string LastAccessedTime { get; set; }

                        /// <summary>
                        /// <para>The RAM code of the cloud service.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>ram</para>
                        /// </summary>
                        [NameInMap("RAMCode")]
                        [Validation(Required=false)]
                        public string RAMCode { get; set; }

                        /// <summary>
                        /// <para>The list of associated cloud service codes.</para>
                        /// </summary>
                        [NameInMap("ServiceCodes")]
                        [Validation(Required=false)]
                        public List<string> ServiceCodes { get; set; }

                    }

                    /// <summary>
                    /// <para>The number of services accessible to and accessed by the RAM identity.</para>
                    /// </summary>
                    [NameInMap("ServiceSummary")]
                    [Validation(Required=false)]
                    public GetFindingResponseBodyFindingFindingDetailInactiveUserDetailServiceSummary ServiceSummary { get; set; }
                    public class GetFindingResponseBodyFindingFindingDetailInactiveUserDetailServiceSummary : TeaModel {
                        /// <summary>
                        /// <para>The number of cloud services accessed by the RAM identity within the calculation period.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>3</para>
                        /// </summary>
                        [NameInMap("Accessed")]
                        [Validation(Required=false)]
                        public int? Accessed { get; set; }

                        /// <summary>
                        /// <para>The number of cloud services accessible to the RAM identity.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>10</para>
                        /// </summary>
                        [NameInMap("Granted")]
                        [Validation(Required=false)]
                        public int? Granted { get; set; }

                    }

                }

                /// <summary>
                /// <para>The details of the over-privileged role type.</para>
                /// </summary>
                [NameInMap("OverPrivilegedRoleDetail")]
                [Validation(Required=false)]
                public GetFindingResponseBodyFindingFindingDetailOverPrivilegedRoleDetail OverPrivilegedRoleDetail { get; set; }
                public class GetFindingResponseBodyFindingFindingDetailOverPrivilegedRoleDetail : TeaModel {
                    /// <summary>
                    /// <para>The identity details.</para>
                    /// </summary>
                    [NameInMap("IdentityDetail")]
                    [Validation(Required=false)]
                    public GetFindingResponseBodyFindingFindingDetailOverPrivilegedRoleDetailIdentityDetail IdentityDetail { get; set; }
                    public class GetFindingResponseBodyFindingFindingDetailOverPrivilegedRoleDetailIdentityDetail : TeaModel {
                        /// <summary>
                        /// <para>The time when the identity (RAM user or role) was created. The time is in ISO 8601 format and the UTC time zone.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>2023-06-01T10:00:00Z</para>
                        /// </summary>
                        [NameInMap("CreatedTime")]
                        [Validation(Required=false)]
                        public string CreatedTime { get; set; }

                        /// <summary>
                        /// <para>The unique ID of the identity.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>28877424550****</para>
                        /// </summary>
                        [NameInMap("Id")]
                        [Validation(Required=false)]
                        public string Id { get; set; }

                        /// <summary>
                        /// <para>The time when the identity was last active. The time is in ISO 8601 format and the UTC time zone.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>2024-01-20T15:30:00Z</para>
                        /// </summary>
                        [NameInMap("LastActiveTime")]
                        [Validation(Required=false)]
                        public string LastActiveTime { get; set; }

                    }

                    /// <summary>
                    /// <para>The list of details about the services accessible to the RAM identity.</para>
                    /// </summary>
                    [NameInMap("ServiceDetails")]
                    [Validation(Required=false)]
                    public List<GetFindingResponseBodyFindingFindingDetailOverPrivilegedRoleDetailServiceDetails> ServiceDetails { get; set; }
                    public class GetFindingResponseBodyFindingFindingDetailOverPrivilegedRoleDetailServiceDetails : TeaModel {
                        /// <summary>
                        /// <para>The list of details about the actions accessible to the RAM identity under the service.</para>
                        /// </summary>
                        [NameInMap("ActionDetails")]
                        [Validation(Required=false)]
                        public List<GetFindingResponseBodyFindingFindingDetailOverPrivilegedRoleDetailServiceDetailsActionDetails> ActionDetails { get; set; }
                        public class GetFindingResponseBodyFindingFindingDetailOverPrivilegedRoleDetailServiceDetailsActionDetails : TeaModel {
                            /// <summary>
                            /// <para>The action information of the cloud service.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>oss:GetObject</para>
                            /// </summary>
                            [NameInMap("ActionName")]
                            [Validation(Required=false)]
                            public string ActionName { get; set; }

                            /// <summary>
                            /// <para>Indicates whether the action is a privileged action.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>true</para>
                            /// </summary>
                            [NameInMap("IsPrivilege")]
                            [Validation(Required=false)]
                            public bool? IsPrivilege { get; set; }

                            /// <summary>
                            /// <para>The date and time when the RAM identity last attempted to access the action. The time is in ISO 8601 format and the UTC time zone.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>2024-01-10T09:00:00Z</para>
                            /// </summary>
                            [NameInMap("LastAccessedTime")]
                            [Validation(Required=false)]
                            public string LastAccessedTime { get; set; }

                        }

                        /// <summary>
                        /// <para>The number of actions accessible to and accessed by the RAM identity under the service.</para>
                        /// </summary>
                        [NameInMap("ActionSummary")]
                        [Validation(Required=false)]
                        public GetFindingResponseBodyFindingFindingDetailOverPrivilegedRoleDetailServiceDetailsActionSummary ActionSummary { get; set; }
                        public class GetFindingResponseBodyFindingFindingDetailOverPrivilegedRoleDetailServiceDetailsActionSummary : TeaModel {
                            /// <summary>
                            /// <para>The number of actions accessed by the RAM identity under the service within the calculation period.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>5</para>
                            /// </summary>
                            [NameInMap("Accessed")]
                            [Validation(Required=false)]
                            public int? Accessed { get; set; }

                            /// <summary>
                            /// <para>The number of actions accessible to the RAM identity under the service.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>20</para>
                            /// </summary>
                            [NameInMap("Granted")]
                            [Validation(Required=false)]
                            public int? Granted { get; set; }

                        }

                        /// <summary>
                        /// <para>The date and time when the RAM identity last attempted to access the service. The time is in ISO 8601 format and the UTC time zone.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>2024-01-15T12:00:00Z</para>
                        /// </summary>
                        [NameInMap("LastAccessedTime")]
                        [Validation(Required=false)]
                        public string LastAccessedTime { get; set; }

                        /// <summary>
                        /// <para>The RAM code of the cloud service.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>ram</para>
                        /// </summary>
                        [NameInMap("RAMCode")]
                        [Validation(Required=false)]
                        public string RAMCode { get; set; }

                        /// <summary>
                        /// <para>The list of associated cloud service codes.</para>
                        /// </summary>
                        [NameInMap("ServiceCodes")]
                        [Validation(Required=false)]
                        public List<string> ServiceCodes { get; set; }

                    }

                    /// <summary>
                    /// <para>The number of services accessible to and accessed by the RAM identity.</para>
                    /// </summary>
                    [NameInMap("ServiceSummary")]
                    [Validation(Required=false)]
                    public GetFindingResponseBodyFindingFindingDetailOverPrivilegedRoleDetailServiceSummary ServiceSummary { get; set; }
                    public class GetFindingResponseBodyFindingFindingDetailOverPrivilegedRoleDetailServiceSummary : TeaModel {
                        /// <summary>
                        /// <para>The number of cloud services accessed by the RAM identity within the calculation period.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>3</para>
                        /// </summary>
                        [NameInMap("Accessed")]
                        [Validation(Required=false)]
                        public int? Accessed { get; set; }

                        /// <summary>
                        /// <para>The number of cloud services accessible to the RAM identity.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>10</para>
                        /// </summary>
                        [NameInMap("Granted")]
                        [Validation(Required=false)]
                        public int? Granted { get; set; }

                    }

                }

                /// <summary>
                /// <para>The details of the over-authorization user type.</para>
                /// </summary>
                [NameInMap("OverPrivilegedUserDetail")]
                [Validation(Required=false)]
                public GetFindingResponseBodyFindingFindingDetailOverPrivilegedUserDetail OverPrivilegedUserDetail { get; set; }
                public class GetFindingResponseBodyFindingFindingDetailOverPrivilegedUserDetail : TeaModel {
                    /// <summary>
                    /// <para>The identity details.</para>
                    /// </summary>
                    [NameInMap("IdentityDetail")]
                    [Validation(Required=false)]
                    public GetFindingResponseBodyFindingFindingDetailOverPrivilegedUserDetailIdentityDetail IdentityDetail { get; set; }
                    public class GetFindingResponseBodyFindingFindingDetailOverPrivilegedUserDetailIdentityDetail : TeaModel {
                        /// <summary>
                        /// <para>The time when the identity (RAM user or role) was created. The time is in ISO 8601 format and the UTC time zone.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>2023-06-01T10:00:00Z</para>
                        /// </summary>
                        [NameInMap("CreatedTime")]
                        [Validation(Required=false)]
                        public string CreatedTime { get; set; }

                        /// <summary>
                        /// <para>The unique ID of the identity.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>28877424550****</para>
                        /// </summary>
                        [NameInMap("Id")]
                        [Validation(Required=false)]
                        public string Id { get; set; }

                        /// <summary>
                        /// <para>The time when the identity was last active. The time is in ISO 8601 format and the UTC time zone.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>2024-01-20T15:30:00Z</para>
                        /// </summary>
                        [NameInMap("LastActiveTime")]
                        [Validation(Required=false)]
                        public string LastActiveTime { get; set; }

                    }

                    /// <summary>
                    /// <para>The list of details about the services accessible to the RAM identity.</para>
                    /// </summary>
                    [NameInMap("ServiceDetails")]
                    [Validation(Required=false)]
                    public List<GetFindingResponseBodyFindingFindingDetailOverPrivilegedUserDetailServiceDetails> ServiceDetails { get; set; }
                    public class GetFindingResponseBodyFindingFindingDetailOverPrivilegedUserDetailServiceDetails : TeaModel {
                        /// <summary>
                        /// <para>The list of details about the actions accessible to the RAM identity under the service.</para>
                        /// </summary>
                        [NameInMap("ActionDetails")]
                        [Validation(Required=false)]
                        public List<GetFindingResponseBodyFindingFindingDetailOverPrivilegedUserDetailServiceDetailsActionDetails> ActionDetails { get; set; }
                        public class GetFindingResponseBodyFindingFindingDetailOverPrivilegedUserDetailServiceDetailsActionDetails : TeaModel {
                            /// <summary>
                            /// <para>The action information of the cloud service.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>oss:GetObject</para>
                            /// </summary>
                            [NameInMap("ActionName")]
                            [Validation(Required=false)]
                            public string ActionName { get; set; }

                            /// <summary>
                            /// <para>Indicates whether the action is a privileged action.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>true</para>
                            /// </summary>
                            [NameInMap("IsPrivilege")]
                            [Validation(Required=false)]
                            public bool? IsPrivilege { get; set; }

                            /// <summary>
                            /// <para>The date and time when the RAM identity last attempted to access the action. The time is in ISO 8601 format and the UTC time zone.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>2024-01-10T09:00:00Z</para>
                            /// </summary>
                            [NameInMap("LastAccessedTime")]
                            [Validation(Required=false)]
                            public string LastAccessedTime { get; set; }

                        }

                        /// <summary>
                        /// <para>The number of actions accessible to and accessed by the RAM identity under the service.</para>
                        /// </summary>
                        [NameInMap("ActionSummary")]
                        [Validation(Required=false)]
                        public GetFindingResponseBodyFindingFindingDetailOverPrivilegedUserDetailServiceDetailsActionSummary ActionSummary { get; set; }
                        public class GetFindingResponseBodyFindingFindingDetailOverPrivilegedUserDetailServiceDetailsActionSummary : TeaModel {
                            /// <summary>
                            /// <para>The number of actions accessed by the RAM identity under the service within the calculation period.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>5</para>
                            /// </summary>
                            [NameInMap("Accessed")]
                            [Validation(Required=false)]
                            public int? Accessed { get; set; }

                            /// <summary>
                            /// <para>The operations that the RAM identity can access under this service.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>20</para>
                            /// </summary>
                            [NameInMap("Granted")]
                            [Validation(Required=false)]
                            public int? Granted { get; set; }

                        }

                        /// <summary>
                        /// <para>The date and time when the RAM identity last attempted to access the service. The time is in ISO 8601 format and the UTC time zone.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>2024-01-15T12:00:00Z</para>
                        /// </summary>
                        [NameInMap("LastAccessedTime")]
                        [Validation(Required=false)]
                        public string LastAccessedTime { get; set; }

                        /// <summary>
                        /// <para>The RAM code of the cloud service.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>ram</para>
                        /// </summary>
                        [NameInMap("RAMCode")]
                        [Validation(Required=false)]
                        public string RAMCode { get; set; }

                        /// <summary>
                        /// <para>The list of associated cloud service codes.</para>
                        /// </summary>
                        [NameInMap("ServiceCodes")]
                        [Validation(Required=false)]
                        public List<string> ServiceCodes { get; set; }

                    }

                    /// <summary>
                    /// <para>The number of services accessible to and accessed by the RAM identity.</para>
                    /// </summary>
                    [NameInMap("ServiceSummary")]
                    [Validation(Required=false)]
                    public GetFindingResponseBodyFindingFindingDetailOverPrivilegedUserDetailServiceSummary ServiceSummary { get; set; }
                    public class GetFindingResponseBodyFindingFindingDetailOverPrivilegedUserDetailServiceSummary : TeaModel {
                        /// <summary>
                        /// <para>The number of cloud services accessed by the RAM identity within the calculation period.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>3</para>
                        /// </summary>
                        [NameInMap("Accessed")]
                        [Validation(Required=false)]
                        public int? Accessed { get; set; }

                        /// <summary>
                        /// <para>The number of cloud services accessible to the RAM identity.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>10</para>
                        /// </summary>
                        [NameInMap("Granted")]
                        [Validation(Required=false)]
                        public int? Granted { get; set; }

                    }

                }

                /// <summary>
                /// <para>The details of the privilege escalation role type.</para>
                /// </summary>
                [NameInMap("PrivilegeEscalationRoleDetail")]
                [Validation(Required=false)]
                public GetFindingResponseBodyFindingFindingDetailPrivilegeEscalationRoleDetail PrivilegeEscalationRoleDetail { get; set; }
                public class GetFindingResponseBodyFindingFindingDetailPrivilegeEscalationRoleDetail : TeaModel {
                    /// <summary>
                    /// <para>The identity details.</para>
                    /// </summary>
                    [NameInMap("IdentityDetail")]
                    [Validation(Required=false)]
                    public GetFindingResponseBodyFindingFindingDetailPrivilegeEscalationRoleDetailIdentityDetail IdentityDetail { get; set; }
                    public class GetFindingResponseBodyFindingFindingDetailPrivilegeEscalationRoleDetailIdentityDetail : TeaModel {
                        /// <summary>
                        /// <para>The time when the identity (RAM user or role) was created. The time is in ISO 8601 format and the UTC time zone.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>2023-06-01T10:00:00Z</para>
                        /// </summary>
                        [NameInMap("CreatedTime")]
                        [Validation(Required=false)]
                        public string CreatedTime { get; set; }

                        /// <summary>
                        /// <para>The unique ID of the identity.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>28877424550****</para>
                        /// </summary>
                        [NameInMap("Id")]
                        [Validation(Required=false)]
                        public string Id { get; set; }

                        /// <summary>
                        /// <para>The time when the identity was last active. The time is in ISO 8601 format and the UTC time zone.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>2024-01-20T15:30:00Z</para>
                        /// </summary>
                        [NameInMap("LastActiveTime")]
                        [Validation(Required=false)]
                        public string LastActiveTime { get; set; }

                    }

                    /// <summary>
                    /// <para>The list of details about the services accessible to the RAM identity.</para>
                    /// </summary>
                    [NameInMap("ServiceDetails")]
                    [Validation(Required=false)]
                    public List<GetFindingResponseBodyFindingFindingDetailPrivilegeEscalationRoleDetailServiceDetails> ServiceDetails { get; set; }
                    public class GetFindingResponseBodyFindingFindingDetailPrivilegeEscalationRoleDetailServiceDetails : TeaModel {
                        /// <summary>
                        /// <para>The list of details about the actions accessible to the RAM identity under the service.</para>
                        /// </summary>
                        [NameInMap("ActionDetails")]
                        [Validation(Required=false)]
                        public List<GetFindingResponseBodyFindingFindingDetailPrivilegeEscalationRoleDetailServiceDetailsActionDetails> ActionDetails { get; set; }
                        public class GetFindingResponseBodyFindingFindingDetailPrivilegeEscalationRoleDetailServiceDetailsActionDetails : TeaModel {
                            /// <summary>
                            /// <para>The action information of the cloud service.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>oss:GetObject</para>
                            /// </summary>
                            [NameInMap("ActionName")]
                            [Validation(Required=false)]
                            public string ActionName { get; set; }

                            /// <summary>
                            /// <para>Indicates whether the action is a privileged action.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>true</para>
                            /// </summary>
                            [NameInMap("IsPrivilege")]
                            [Validation(Required=false)]
                            public bool? IsPrivilege { get; set; }

                            /// <summary>
                            /// <para>The date and time when the RAM identity last attempted to access the action. The time is in ISO 8601 format and the UTC time zone.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>2024-01-10T09:00:00Z</para>
                            /// </summary>
                            [NameInMap("LastAccessedTime")]
                            [Validation(Required=false)]
                            public string LastAccessedTime { get; set; }

                        }

                        /// <summary>
                        /// <para>The number of actions accessible to and accessed by the RAM identity under the service.</para>
                        /// </summary>
                        [NameInMap("ActionSummary")]
                        [Validation(Required=false)]
                        public GetFindingResponseBodyFindingFindingDetailPrivilegeEscalationRoleDetailServiceDetailsActionSummary ActionSummary { get; set; }
                        public class GetFindingResponseBodyFindingFindingDetailPrivilegeEscalationRoleDetailServiceDetailsActionSummary : TeaModel {
                            /// <summary>
                            /// <para>The number of actions accessed by the RAM identity under the service within the calculation period.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>5</para>
                            /// </summary>
                            [NameInMap("Accessed")]
                            [Validation(Required=false)]
                            public int? Accessed { get; set; }

                            /// <summary>
                            /// <para>The operations that the RAM identity can access under this service.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>20</para>
                            /// </summary>
                            [NameInMap("Granted")]
                            [Validation(Required=false)]
                            public int? Granted { get; set; }

                        }

                        /// <summary>
                        /// <para>The date and time when the RAM identity last attempted to access the service. The time is in ISO 8601 format and the UTC time zone.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>2024-01-15T12:00:00Z</para>
                        /// </summary>
                        [NameInMap("LastAccessedTime")]
                        [Validation(Required=false)]
                        public string LastAccessedTime { get; set; }

                        /// <summary>
                        /// <para>The RAM code of the cloud service.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>ram</para>
                        /// </summary>
                        [NameInMap("RAMCode")]
                        [Validation(Required=false)]
                        public string RAMCode { get; set; }

                        /// <summary>
                        /// <para>The list of associated cloud service codes.</para>
                        /// </summary>
                        [NameInMap("ServiceCodes")]
                        [Validation(Required=false)]
                        public List<string> ServiceCodes { get; set; }

                    }

                    /// <summary>
                    /// <para>The number of services accessible to and accessed by the RAM identity.</para>
                    /// </summary>
                    [NameInMap("ServiceSummary")]
                    [Validation(Required=false)]
                    public GetFindingResponseBodyFindingFindingDetailPrivilegeEscalationRoleDetailServiceSummary ServiceSummary { get; set; }
                    public class GetFindingResponseBodyFindingFindingDetailPrivilegeEscalationRoleDetailServiceSummary : TeaModel {
                        /// <summary>
                        /// <para>The number of cloud services accessed by the RAM identity within the calculation period.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>3</para>
                        /// </summary>
                        [NameInMap("Accessed")]
                        [Validation(Required=false)]
                        public int? Accessed { get; set; }

                        /// <summary>
                        /// <para>The number of cloud services accessible to the RAM identity.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>10</para>
                        /// </summary>
                        [NameInMap("Granted")]
                        [Validation(Required=false)]
                        public int? Granted { get; set; }

                    }

                }

                /// <summary>
                /// <para>The details of the privilege escalation user type.</para>
                /// </summary>
                [NameInMap("PrivilegeEscalationUserDetail")]
                [Validation(Required=false)]
                public GetFindingResponseBodyFindingFindingDetailPrivilegeEscalationUserDetail PrivilegeEscalationUserDetail { get; set; }
                public class GetFindingResponseBodyFindingFindingDetailPrivilegeEscalationUserDetail : TeaModel {
                    /// <summary>
                    /// <para>The identity details.</para>
                    /// </summary>
                    [NameInMap("IdentityDetail")]
                    [Validation(Required=false)]
                    public GetFindingResponseBodyFindingFindingDetailPrivilegeEscalationUserDetailIdentityDetail IdentityDetail { get; set; }
                    public class GetFindingResponseBodyFindingFindingDetailPrivilegeEscalationUserDetailIdentityDetail : TeaModel {
                        /// <summary>
                        /// <para>The time when the identity (RAM user or role) was created. The time is in ISO 8601 format and the UTC time zone.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>2023-06-01T10:00:00Z</para>
                        /// </summary>
                        [NameInMap("CreatedTime")]
                        [Validation(Required=false)]
                        public string CreatedTime { get; set; }

                        /// <summary>
                        /// <para>The unique ID of the identity.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>28877424550****</para>
                        /// </summary>
                        [NameInMap("Id")]
                        [Validation(Required=false)]
                        public string Id { get; set; }

                        /// <summary>
                        /// <para>The time when the identity was last active. The time is in ISO 8601 format and the UTC time zone.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>2024-01-20T15:30:00Z</para>
                        /// </summary>
                        [NameInMap("LastActiveTime")]
                        [Validation(Required=false)]
                        public string LastActiveTime { get; set; }

                    }

                    /// <summary>
                    /// <para>The list of details about the services accessible to the RAM identity.</para>
                    /// </summary>
                    [NameInMap("ServiceDetails")]
                    [Validation(Required=false)]
                    public List<GetFindingResponseBodyFindingFindingDetailPrivilegeEscalationUserDetailServiceDetails> ServiceDetails { get; set; }
                    public class GetFindingResponseBodyFindingFindingDetailPrivilegeEscalationUserDetailServiceDetails : TeaModel {
                        /// <summary>
                        /// <para>The list of details about the actions accessible to the RAM identity under the service.</para>
                        /// </summary>
                        [NameInMap("ActionDetails")]
                        [Validation(Required=false)]
                        public List<GetFindingResponseBodyFindingFindingDetailPrivilegeEscalationUserDetailServiceDetailsActionDetails> ActionDetails { get; set; }
                        public class GetFindingResponseBodyFindingFindingDetailPrivilegeEscalationUserDetailServiceDetailsActionDetails : TeaModel {
                            /// <summary>
                            /// <para>The action information of the cloud service.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>oss:GetObject</para>
                            /// </summary>
                            [NameInMap("ActionName")]
                            [Validation(Required=false)]
                            public string ActionName { get; set; }

                            /// <summary>
                            /// <para>Indicates whether the action is a privileged action.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>true</para>
                            /// </summary>
                            [NameInMap("IsPrivilege")]
                            [Validation(Required=false)]
                            public bool? IsPrivilege { get; set; }

                            /// <summary>
                            /// <para>The date and time when the RAM identity last attempted to access the action. The time is in ISO 8601 format and the UTC time zone.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>2024-01-10T09:00:00Z</para>
                            /// </summary>
                            [NameInMap("LastAccessedTime")]
                            [Validation(Required=false)]
                            public string LastAccessedTime { get; set; }

                        }

                        /// <summary>
                        /// <para>The number of actions accessible to and accessed by the RAM identity under the service.</para>
                        /// </summary>
                        [NameInMap("ActionSummary")]
                        [Validation(Required=false)]
                        public GetFindingResponseBodyFindingFindingDetailPrivilegeEscalationUserDetailServiceDetailsActionSummary ActionSummary { get; set; }
                        public class GetFindingResponseBodyFindingFindingDetailPrivilegeEscalationUserDetailServiceDetailsActionSummary : TeaModel {
                            /// <summary>
                            /// <para>The number of actions accessed by the RAM identity under the service within the calculation period.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>5</para>
                            /// </summary>
                            [NameInMap("Accessed")]
                            [Validation(Required=false)]
                            public int? Accessed { get; set; }

                            /// <summary>
                            /// <para>The operations that the RAM identity can access under this service.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>20</para>
                            /// </summary>
                            [NameInMap("Granted")]
                            [Validation(Required=false)]
                            public int? Granted { get; set; }

                        }

                        /// <summary>
                        /// <para>The date and time when the RAM identity last attempted to access the service. The time is in ISO 8601 format and the UTC time zone.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>2024-01-15T12:00:00Z</para>
                        /// </summary>
                        [NameInMap("LastAccessedTime")]
                        [Validation(Required=false)]
                        public string LastAccessedTime { get; set; }

                        /// <summary>
                        /// <para>The RAM code of the cloud service.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>ram</para>
                        /// </summary>
                        [NameInMap("RAMCode")]
                        [Validation(Required=false)]
                        public string RAMCode { get; set; }

                        /// <summary>
                        /// <para>The list of associated cloud service codes.</para>
                        /// </summary>
                        [NameInMap("ServiceCodes")]
                        [Validation(Required=false)]
                        public List<string> ServiceCodes { get; set; }

                    }

                    /// <summary>
                    /// <para>The number of services accessible to and accessed by the RAM identity.</para>
                    /// </summary>
                    [NameInMap("ServiceSummary")]
                    [Validation(Required=false)]
                    public GetFindingResponseBodyFindingFindingDetailPrivilegeEscalationUserDetailServiceSummary ServiceSummary { get; set; }
                    public class GetFindingResponseBodyFindingFindingDetailPrivilegeEscalationUserDetailServiceSummary : TeaModel {
                        /// <summary>
                        /// <para>The number of cloud services accessed by the RAM identity within the calculation period.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>3</para>
                        /// </summary>
                        [NameInMap("Accessed")]
                        [Validation(Required=false)]
                        public int? Accessed { get; set; }

                        /// <summary>
                        /// <para>The number of cloud services accessible to the RAM identity.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>10</para>
                        /// </summary>
                        [NameInMap("Granted")]
                        [Validation(Required=false)]
                        public int? Granted { get; set; }

                    }

                }

                /// <summary>
                /// <para>The details of the super administrator role type.</para>
                /// </summary>
                [NameInMap("SuperRoleDetail")]
                [Validation(Required=false)]
                public GetFindingResponseBodyFindingFindingDetailSuperRoleDetail SuperRoleDetail { get; set; }
                public class GetFindingResponseBodyFindingFindingDetailSuperRoleDetail : TeaModel {
                    /// <summary>
                    /// <para>The identity details.</para>
                    /// </summary>
                    [NameInMap("IdentityDetail")]
                    [Validation(Required=false)]
                    public GetFindingResponseBodyFindingFindingDetailSuperRoleDetailIdentityDetail IdentityDetail { get; set; }
                    public class GetFindingResponseBodyFindingFindingDetailSuperRoleDetailIdentityDetail : TeaModel {
                        /// <summary>
                        /// <para>The time when the identity (RAM user or role) was created. The time is in ISO 8601 format and the UTC time zone.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>2023-06-01T10:00:00Z</para>
                        /// </summary>
                        [NameInMap("CreatedTime")]
                        [Validation(Required=false)]
                        public string CreatedTime { get; set; }

                        /// <summary>
                        /// <para>The unique ID of the identity.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>28877424550****</para>
                        /// </summary>
                        [NameInMap("Id")]
                        [Validation(Required=false)]
                        public string Id { get; set; }

                        /// <summary>
                        /// <para>The time when the identity was last active. The time is in ISO 8601 format and the UTC time zone.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>2024-01-20T15:30:00Z</para>
                        /// </summary>
                        [NameInMap("LastActiveTime")]
                        [Validation(Required=false)]
                        public string LastActiveTime { get; set; }

                    }

                    /// <summary>
                    /// <para>The list of details about the services accessible to the RAM identity.</para>
                    /// </summary>
                    [NameInMap("ServiceDetails")]
                    [Validation(Required=false)]
                    public List<GetFindingResponseBodyFindingFindingDetailSuperRoleDetailServiceDetails> ServiceDetails { get; set; }
                    public class GetFindingResponseBodyFindingFindingDetailSuperRoleDetailServiceDetails : TeaModel {
                        /// <summary>
                        /// <para>The list of details about the actions accessible to the RAM identity under the service.</para>
                        /// </summary>
                        [NameInMap("ActionDetails")]
                        [Validation(Required=false)]
                        public List<GetFindingResponseBodyFindingFindingDetailSuperRoleDetailServiceDetailsActionDetails> ActionDetails { get; set; }
                        public class GetFindingResponseBodyFindingFindingDetailSuperRoleDetailServiceDetailsActionDetails : TeaModel {
                            /// <summary>
                            /// <para>The action information of the cloud service.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>oss:GetObject</para>
                            /// </summary>
                            [NameInMap("ActionName")]
                            [Validation(Required=false)]
                            public string ActionName { get; set; }

                            /// <summary>
                            /// <para>Indicates whether the action is a privileged action.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>true</para>
                            /// </summary>
                            [NameInMap("IsPrivilege")]
                            [Validation(Required=false)]
                            public bool? IsPrivilege { get; set; }

                            /// <summary>
                            /// <para>The date and time when the RAM identity last attempted to access the action. The time is in ISO 8601 format and the UTC time zone.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>2024-01-10T09:00:00Z</para>
                            /// </summary>
                            [NameInMap("LastAccessedTime")]
                            [Validation(Required=false)]
                            public string LastAccessedTime { get; set; }

                        }

                        /// <summary>
                        /// <para>The number of actions accessible to and accessed by the RAM identity under the service.</para>
                        /// </summary>
                        [NameInMap("ActionSummary")]
                        [Validation(Required=false)]
                        public GetFindingResponseBodyFindingFindingDetailSuperRoleDetailServiceDetailsActionSummary ActionSummary { get; set; }
                        public class GetFindingResponseBodyFindingFindingDetailSuperRoleDetailServiceDetailsActionSummary : TeaModel {
                            /// <summary>
                            /// <para>The number of actions accessed by the RAM identity under the service within the calculation period.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>5</para>
                            /// </summary>
                            [NameInMap("Accessed")]
                            [Validation(Required=false)]
                            public int? Accessed { get; set; }

                            /// <summary>
                            /// <para>The operations that the RAM identity can access under this service.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>20</para>
                            /// </summary>
                            [NameInMap("Granted")]
                            [Validation(Required=false)]
                            public int? Granted { get; set; }

                        }

                        /// <summary>
                        /// <para>The date and time when the RAM identity last attempted to access the service. The time is in ISO 8601 format and the UTC time zone.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>2024-01-15T12:00:00Z</para>
                        /// </summary>
                        [NameInMap("LastAccessedTime")]
                        [Validation(Required=false)]
                        public string LastAccessedTime { get; set; }

                        /// <summary>
                        /// <para>The RAM code of the cloud service.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>ram</para>
                        /// </summary>
                        [NameInMap("RAMCode")]
                        [Validation(Required=false)]
                        public string RAMCode { get; set; }

                        /// <summary>
                        /// <para>The list of associated cloud service codes.</para>
                        /// </summary>
                        [NameInMap("ServiceCodes")]
                        [Validation(Required=false)]
                        public List<string> ServiceCodes { get; set; }

                    }

                    /// <summary>
                    /// <para>The number of services accessible to and accessed by the RAM identity.</para>
                    /// </summary>
                    [NameInMap("ServiceSummary")]
                    [Validation(Required=false)]
                    public GetFindingResponseBodyFindingFindingDetailSuperRoleDetailServiceSummary ServiceSummary { get; set; }
                    public class GetFindingResponseBodyFindingFindingDetailSuperRoleDetailServiceSummary : TeaModel {
                        /// <summary>
                        /// <para>The number of cloud services accessed by the RAM identity within the calculation period.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>3</para>
                        /// </summary>
                        [NameInMap("Accessed")]
                        [Validation(Required=false)]
                        public int? Accessed { get; set; }

                        /// <summary>
                        /// <para>The number of cloud services accessible to the RAM identity.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>10</para>
                        /// </summary>
                        [NameInMap("Granted")]
                        [Validation(Required=false)]
                        public int? Granted { get; set; }

                    }

                }

                /// <summary>
                /// <para>The details of the super administrator user type.</para>
                /// </summary>
                [NameInMap("SuperUserDetail")]
                [Validation(Required=false)]
                public GetFindingResponseBodyFindingFindingDetailSuperUserDetail SuperUserDetail { get; set; }
                public class GetFindingResponseBodyFindingFindingDetailSuperUserDetail : TeaModel {
                    /// <summary>
                    /// <para>The identity details.</para>
                    /// </summary>
                    [NameInMap("IdentityDetail")]
                    [Validation(Required=false)]
                    public GetFindingResponseBodyFindingFindingDetailSuperUserDetailIdentityDetail IdentityDetail { get; set; }
                    public class GetFindingResponseBodyFindingFindingDetailSuperUserDetailIdentityDetail : TeaModel {
                        /// <summary>
                        /// <para>The time when the identity (RAM user or role) was created. The time is in ISO 8601 format and the UTC time zone.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>2023-06-01T10:00:00Z</para>
                        /// </summary>
                        [NameInMap("CreatedTime")]
                        [Validation(Required=false)]
                        public string CreatedTime { get; set; }

                        /// <summary>
                        /// <para>The unique ID of the identity.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>28877424550******</para>
                        /// </summary>
                        [NameInMap("Id")]
                        [Validation(Required=false)]
                        public string Id { get; set; }

                        /// <summary>
                        /// <para>The time when the identity was last active. The time is in ISO 8601 format and the UTC time zone.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>2024-01-20T15:30:00Z</para>
                        /// </summary>
                        [NameInMap("LastActiveTime")]
                        [Validation(Required=false)]
                        public string LastActiveTime { get; set; }

                    }

                    /// <summary>
                    /// <para>The list of details about the services accessible to the RAM identity.</para>
                    /// </summary>
                    [NameInMap("ServiceDetails")]
                    [Validation(Required=false)]
                    public List<GetFindingResponseBodyFindingFindingDetailSuperUserDetailServiceDetails> ServiceDetails { get; set; }
                    public class GetFindingResponseBodyFindingFindingDetailSuperUserDetailServiceDetails : TeaModel {
                        /// <summary>
                        /// <para>The list of details about the actions accessible to the RAM identity under the service.</para>
                        /// </summary>
                        [NameInMap("ActionDetails")]
                        [Validation(Required=false)]
                        public List<GetFindingResponseBodyFindingFindingDetailSuperUserDetailServiceDetailsActionDetails> ActionDetails { get; set; }
                        public class GetFindingResponseBodyFindingFindingDetailSuperUserDetailServiceDetailsActionDetails : TeaModel {
                            /// <summary>
                            /// <para>The action information of the cloud service.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>oss:GetObject</para>
                            /// </summary>
                            [NameInMap("ActionName")]
                            [Validation(Required=false)]
                            public string ActionName { get; set; }

                            /// <summary>
                            /// <para>Indicates whether the action is a privileged action.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>true</para>
                            /// </summary>
                            [NameInMap("IsPrivilege")]
                            [Validation(Required=false)]
                            public bool? IsPrivilege { get; set; }

                            /// <summary>
                            /// <para>The date and time when the RAM identity last attempted to access the action. The time is in ISO 8601 format and the UTC time zone.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>2024-01-10T09:00:00Z</para>
                            /// </summary>
                            [NameInMap("LastAccessedTime")]
                            [Validation(Required=false)]
                            public string LastAccessedTime { get; set; }

                        }

                        /// <summary>
                        /// <para>The number of actions accessible to and accessed by the RAM identity under the service.</para>
                        /// </summary>
                        [NameInMap("ActionSummary")]
                        [Validation(Required=false)]
                        public GetFindingResponseBodyFindingFindingDetailSuperUserDetailServiceDetailsActionSummary ActionSummary { get; set; }
                        public class GetFindingResponseBodyFindingFindingDetailSuperUserDetailServiceDetailsActionSummary : TeaModel {
                            /// <summary>
                            /// <para>The number of actions accessed by the RAM identity under the service within the calculation period.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>5</para>
                            /// </summary>
                            [NameInMap("Accessed")]
                            [Validation(Required=false)]
                            public int? Accessed { get; set; }

                            /// <summary>
                            /// <para>The operations that the RAM identity can access under this service.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>20</para>
                            /// </summary>
                            [NameInMap("Granted")]
                            [Validation(Required=false)]
                            public int? Granted { get; set; }

                        }

                        /// <summary>
                        /// <para>The date and time when the RAM identity last attempted to access the service. The time is in ISO 8601 format and the UTC time zone.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>2024-01-15T12:00:00Z</para>
                        /// </summary>
                        [NameInMap("LastAccessedTime")]
                        [Validation(Required=false)]
                        public string LastAccessedTime { get; set; }

                        /// <summary>
                        /// <para>The RAM code of the cloud service.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>ram</para>
                        /// </summary>
                        [NameInMap("RAMCode")]
                        [Validation(Required=false)]
                        public string RAMCode { get; set; }

                        /// <summary>
                        /// <para>The list of associated cloud service codes.</para>
                        /// </summary>
                        [NameInMap("ServiceCodes")]
                        [Validation(Required=false)]
                        public List<string> ServiceCodes { get; set; }

                    }

                    /// <summary>
                    /// <para>The number of services accessible to and accessed by the RAM identity.</para>
                    /// </summary>
                    [NameInMap("ServiceSummary")]
                    [Validation(Required=false)]
                    public GetFindingResponseBodyFindingFindingDetailSuperUserDetailServiceSummary ServiceSummary { get; set; }
                    public class GetFindingResponseBodyFindingFindingDetailSuperUserDetailServiceSummary : TeaModel {
                        /// <summary>
                        /// <para>The number of cloud services accessed by the RAM identity within the calculation period.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>3</para>
                        /// </summary>
                        [NameInMap("Accessed")]
                        [Validation(Required=false)]
                        public int? Accessed { get; set; }

                        /// <summary>
                        /// <para>The number of cloud services accessible to the RAM identity.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>10</para>
                        /// </summary>
                        [NameInMap("Granted")]
                        [Validation(Required=false)]
                        public int? Granted { get; set; }

                    }

                }

            }

            /// <summary>
            /// <para>The type of the finding.</para>
            /// 
            /// <b>Example:</b>
            /// <para>PrivilegeEscalationUser</para>
            /// </summary>
            [NameInMap("FindingType")]
            [Validation(Required=false)]
            public string FindingType { get; set; }

            /// <summary>
            /// <para>Finding Id</para>
            /// 
            /// <b>Example:</b>
            /// <para>da167948-446e-4df8-b8cb-159a3930f148</para>
            /// </summary>
            [NameInMap("Id")]
            [Validation(Required=false)]
            public string Id { get; set; }

            /// <summary>
            /// <para>The ARN of the resource.</para>
            /// 
            /// <b>Example:</b>
            /// <para>acs:ram::1234567890123:user/user-example</para>
            /// </summary>
            [NameInMap("ResourceArn")]
            [Validation(Required=false)]
            public string ResourceArn { get; set; }

            /// <summary>
            /// <para>The ID of the account that owns the resource analyzed by the finding.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1234567890123</para>
            /// </summary>
            [NameInMap("ResourceOwnerAccount")]
            [Validation(Required=false)]
            public string ResourceOwnerAccount { get; set; }

            /// <summary>
            /// <para>The type of the resource, formatted as the unified identifier definition for Alibaba Cloud resources.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ACS::RAM::User</para>
            /// </summary>
            [NameInMap("ResourceType")]
            [Validation(Required=false)]
            public string ResourceType { get; set; }

            /// <summary>
            /// <para>The status of the finding.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Active</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The time when the finding for the resource was updated. The time is in ISO 8601 format and the UTC time zone.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-05-19T02:25:51Z</para>
            /// </summary>
            [NameInMap("UpdatedTime")]
            [Validation(Required=false)]
            public string UpdatedTime { get; set; }

        }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>DF8CE4A2-E2E8-57B5-B675-2E30416E9385</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
