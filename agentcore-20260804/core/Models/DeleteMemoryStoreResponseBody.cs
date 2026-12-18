// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class DeleteMemoryStoreResponseBody : TeaModel {
        /// <summary>
        /// <para>The business status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SUCCESS</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The MemoryStore details.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public DeleteMemoryStoreResponseBodyData Data { get; set; }
        public class DeleteMemoryStoreResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The creation time. The time is in RFC 3339 format. The Z at the end of the example indicates the UTC time zone.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-09-23T10:00:00Z</para>
            /// </summary>
            [NameInMap("createdAt")]
            [Validation(Required=false)]
            public string CreatedAt { get; set; }

            /// <summary>
            /// <para>The MemoryStore description.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Used to save long-term user preferences</para>
            /// </summary>
            [NameInMap("description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The encryption mode and verified coverage of the current memory store.</para>
            /// </summary>
            [NameInMap("encryption")]
            [Validation(Required=false)]
            public DeleteMemoryStoreResponseBodyDataEncryption Encryption { get; set; }
            public class DeleteMemoryStoreResponseBodyDataEncryption : TeaModel {
                /// <summary>
                /// <para>The version of the verified coverage list.</para>
                /// 
                /// <b>Example:</b>
                /// <para>memory-common-pool-memories-ots-v1</para>
                /// </summary>
                [NameInMap("coverageVersion")]
                [Validation(Required=false)]
                public string CoverageVersion { get; set; }

                /// <summary>
                /// <para>The authorization and availability status of the customer key. Refer to the details for the real-time status.</para>
                /// 
                /// <b>Example:</b>
                /// <para>AVAILABLE</para>
                /// </summary>
                [NameInMap("keyStatus")]
                [Validation(Required=false)]
                public string KeyStatus { get; set; }

                /// <summary>
                /// <para>The masked ID of the customer-managed key.</para>
                /// 
                /// <b>Example:</b>
                /// <para>****abcdef</para>
                /// </summary>
                [NameInMap("maskedKeyId")]
                [Validation(Required=false)]
                public string MaskedKeyId { get; set; }

                /// <summary>
                /// <para>The encryption mode. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>NONE: Resource-level KMS encryption is disabled.</description></item>
                /// <item><description>PLATFORM_MANAGED: Platform-managed.</description></item>
                /// <item><description>CUSTOMER_MANAGED: Customer-managed.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>NONE</para>
                /// </summary>
                [NameInMap("mode")]
                [Validation(Required=false)]
                public string Mode { get; set; }

                /// <summary>
                /// <para>The verified coverage. This field is omitted in NONE mode. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>OTS_BASE_TABLES: Independent base tables are verified.</description></item>
                /// <item><description>UNVERIFIED: Coverage is pending verification.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>OTS_BASE_TABLES</para>
                /// </summary>
                [NameInMap("scope")]
                [Validation(Required=false)]
                public string Scope { get; set; }

            }

            /// <summary>
            /// <para>The number of events. You can query this by calling GetMemoryStore.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20</para>
            /// </summary>
            [NameInMap("eventCount")]
            [Validation(Required=false)]
            public long? EventCount { get; set; }

            /// <summary>
            /// <para>The custom extraction instructions.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Extract only long-term preferences explicitly expressed by the user</para>
            /// </summary>
            [NameInMap("extractInstructions")]
            [Validation(Required=false)]
            public string ExtractInstructions { get; set; }

            /// <summary>
            /// <para>The progress of historical backfill and incremental consumption returned when an SLS source is bound.</para>
            /// </summary>
            [NameInMap("importProgress")]
            [Validation(Required=false)]
            public DeleteMemoryStoreResponseBodyDataImportProgress ImportProgress { get; set; }
            public class DeleteMemoryStoreResponseBodyDataImportProgress : TeaModel {
                /// <summary>
                /// <para>The import phase. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>PENDING: Waiting for initialization.</description></item>
                /// <item><description>BACKFILLING: Backfilling in progress.</description></item>
                /// <item><description>FOLLOWING: Historical data has been transferred to incremental consumption.</description></item>
                /// <item><description>RETRYING: Retrying due to dependency errors.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>FOLLOWING</para>
                /// </summary>
                [NameInMap("status")]
                [Validation(Required=false)]
                public string Status { get; set; }

            }

            /// <summary>
            /// <para>The number of valid memories. You can query this by calling GetMemoryStore.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("memoryCount")]
            [Validation(Required=false)]
            public long? MemoryCount { get; set; }

            /// <summary>
            /// <para>The MemoryStore ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ms-2f5f9c5a8d0e4c3b</para>
            /// </summary>
            [NameInMap("memoryStoreId")]
            [Validation(Required=false)]
            public string MemoryStoreId { get; set; }

            /// <summary>
            /// <para>The MemoryStore name. It cannot be modified after creation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>customer-memory</para>
            /// </summary>
            [NameInMap("memoryStoreName")]
            [Validation(Required=false)]
            public string MemoryStoreName { get; set; }

            /// <summary>
            /// <para>The automatic import source bound during creation. This field is returned only for memory stores configured with external imports.</para>
            /// </summary>
            [NameInMap("source")]
            [Validation(Required=false)]
            public DeleteMemoryStoreResponseBodyDataSource Source { get; set; }
            public class DeleteMemoryStoreResponseBodyDataSource : TeaModel {
                /// <summary>
                /// <para>Required when source is specified. Select the AgentLoop AgentSpace and trajectory filter conditions.</para>
                /// </summary>
                [NameInMap("resource")]
                [Validation(Required=false)]
                public DeleteMemoryStoreResponseBodyDataSourceResource Resource { get; set; }
                public class DeleteMemoryStoreResponseBodyDataSourceResource : TeaModel {
                    /// <summary>
                    /// <para>Specifies an exact match for the primary agent name. If this parameter is omitted or an empty array is passed, all agents are imported.</para>
                    /// </summary>
                    [NameInMap("agentIds")]
                    [Validation(Required=false)]
                    public List<string> AgentIds { get; set; }

                    /// <summary>
                    /// <para>Matches any agent name in the trajectory. If this parameter is omitted or an empty array is passed, all agents are matched.</para>
                    /// </summary>
                    [NameInMap("agentNames")]
                    [Validation(Required=false)]
                    public List<string> AgentNames { get; set; }

                    /// <summary>
                    /// <para>Required when source is specified. Enter the name of the AgentLoop space to which the source belongs. It must be in the same region as the workspace to which the memory store belongs. The backend parses the trajectory storage location.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>support-demo</para>
                    /// </summary>
                    [NameInMap("agentSpace")]
                    [Validation(Required=false)]
                    public string AgentSpace { get; set; }

                    /// <summary>
                    /// <para>Read by trajectory reception time in ISO 8601 format. If this parameter is omitted, the import starts from the creation time of the memory store.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>2026-12-02T06:00:00Z</para>
                    /// </summary>
                    [NameInMap("beginTime")]
                    [Validation(Required=false)]
                    public string BeginTime { get; set; }

                    /// <summary>
                    /// <para>A non-negative integer. If this parameter is omitted, no limit is applied.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>3</para>
                    /// </summary>
                    [NameInMap("minStepCount")]
                    [Validation(Required=false)]
                    public int? MinStepCount { get; set; }

                    /// <summary>
                    /// <para>Matches any service name. A single asterisk at the end of the name is supported. If this parameter is omitted or an empty array is passed, all services are matched.</para>
                    /// </summary>
                    [NameInMap("serviceNames")]
                    [Validation(Required=false)]
                    public List<string> ServiceNames { get; set; }

                }

                /// <summary>
                /// <para>Required when source is specified. Valid values: TRAJECTORY (imports AgentLoop trajectories).</para>
                /// 
                /// <b>Example:</b>
                /// <para>TRAJECTORY</para>
                /// </summary>
                [NameInMap("type")]
                [Validation(Required=false)]
                public string Type { get; set; }

            }

            /// <summary>
            /// <para>The lifecycle status of the MemoryStore.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Ready</para>
            /// </summary>
            [NameInMap("status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The last update time. The time is in RFC 3339 format. The Z at the end of the example indicates the UTC time zone.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-09-23T10:05:00Z</para>
            /// </summary>
            [NameInMap("updatedAt")]
            [Validation(Required=false)]
            public string UpdatedAt { get; set; }

            /// <summary>
            /// <para>The AgentCore workspace ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ws-2f5f9c5a8d0e4c3b</para>
            /// </summary>
            [NameInMap("workspaceId")]
            [Validation(Required=false)]
            public string WorkspaceId { get; set; }

        }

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
        /// <para>The response message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>01A00000-0000-0000-0000-000000000001</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful.</para>
        /// </summary>
        [NameInMap("success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
