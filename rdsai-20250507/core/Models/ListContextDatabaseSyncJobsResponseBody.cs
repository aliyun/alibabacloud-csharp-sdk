// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.RdsAi20250507.Models
{
    public class ListContextDatabaseSyncJobsResponseBody : TeaModel {
        /// <summary>
        /// <para>The error code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Sample value</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The returned data.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public ListContextDatabaseSyncJobsResponseBodyData Data { get; set; }
        public class ListContextDatabaseSyncJobsResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The list of import jobs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[{&quot;Id&quot;:&quot;job-as1llqmkol****&quot;, &quot;SourceId&quot;:&quot;src-as1llqmkol****&quot;, &quot;TargetId&quot;:&quot;tg-as1llqmkol****&quot;, &quot;KnowledgeBaseId&quot;:&quot;kb-as1llqmkol****&quot;}]</para>
            /// </summary>
            [NameInMap("Jobs")]
            [Validation(Required=false)]
            public List<ListContextDatabaseSyncJobsResponseBodyDataJobs> Jobs { get; set; }
            public class ListContextDatabaseSyncJobsResponseBodyDataJobs : TeaModel {
                /// <summary>
                /// <para>The reason for the automatic pause.</para>
                /// 
                /// <b>Example:</b>
                /// <para>3 consecutive run failures</para>
                /// </summary>
                [NameInMap("AutoPauseReason")]
                [Validation(Required=false)]
                public string AutoPauseReason { get; set; }

                /// <summary>
                /// <para>Indicates whether the job is automatically paused.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("AutoPaused")]
                [Validation(Required=false)]
                public bool? AutoPaused { get; set; }

                /// <summary>
                /// <para>The configuration version number.</para>
                /// 
                /// <b>Example:</b>
                /// <para>3</para>
                /// </summary>
                [NameInMap("ConfigVersion")]
                [Validation(Required=false)]
                public int? ConfigVersion { get; set; }

                /// <summary>
                /// <para>The custom metadata mapping part of the job. It is a JSON string where keys are metadata field names. This field is not returned if it is not configured.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;Document title&quot;:{&quot;from&quot;:&quot;source.title&quot;}}</para>
                /// </summary>
                [NameInMap("CustomMetadataMapping")]
                [Validation(Required=false)]
                public string CustomMetadataMapping { get; set; }

                /// <summary>
                /// <para>Indicates whether the job is enabled.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("Enabled")]
                [Validation(Required=false)]
                public bool? Enabled { get; set; }

                /// <summary>
                /// <para>The filter conditions.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;include&quot;:[&quot;/R&amp;D documents/<b>&quot;],&quot;exclude&quot;:[&quot;/Archived documents/</b>&quot;],&quot;excludedDocumentIds&quot;:[],&quot;sizeLimit&quot;:2147483648,&quot;typeAllowlist&quot;:[&quot;docx&quot;,&quot;pdf&quot;]}</para>
                /// </summary>
                [NameInMap("Filters")]
                [Validation(Required=false)]
                public ListContextDatabaseSyncJobsResponseBodyDataJobsFilters Filters { get; set; }
                public class ListContextDatabaseSyncJobsResponseBodyDataJobsFilters : TeaModel {
                    /// <summary>
                    /// <para>The list of exclusion rules.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>[&quot;/Archived documents&quot;]</para>
                    /// </summary>
                    [NameInMap("Exclude")]
                    [Validation(Required=false)]
                    public List<string> Exclude { get; set; }

                    /// <summary>
                    /// <para>The list of excluded document IDs.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>[&quot;doc-as1llqmkol****&quot;]</para>
                    /// </summary>
                    [NameInMap("ExcludedDocumentIds")]
                    [Validation(Required=false)]
                    public List<string> ExcludedDocumentIds { get; set; }

                    /// <summary>
                    /// <para>The list of inclusion rules.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>[&quot;/R&amp;D documents&quot;]</para>
                    /// </summary>
                    [NameInMap("Include")]
                    [Validation(Required=false)]
                    public List<string> Include { get; set; }

                    /// <summary>
                    /// <para>The size limit, in bytes.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>2147483648</para>
                    /// </summary>
                    [NameInMap("SizeLimit")]
                    [Validation(Required=false)]
                    public long? SizeLimit { get; set; }

                    /// <summary>
                    /// <para>The list of allowed document types.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>[&quot;docx&quot;, &quot;pdf&quot;]</para>
                    /// </summary>
                    [NameInMap("TypeAllowlist")]
                    [Validation(Required=false)]
                    public List<string> TypeAllowlist { get; set; }

                }

                /// <summary>
                /// <para>The job ID, which is a system-generated UUID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>550e8400-e29b-41d4-a716-446655440000</para>
                /// </summary>
                [NameInMap("Id")]
                [Validation(Required=false)]
                public string Id { get; set; }

                /// <summary>
                /// <para>The currently effective configuration of the job. Currently, only nodeSync is included.</para>
                /// </summary>
                [NameInMap("JobConfig")]
                [Validation(Required=false)]
                public ListContextDatabaseSyncJobsResponseBodyDataJobsJobConfig JobConfig { get; set; }
                public class ListContextDatabaseSyncJobsResponseBodyDataJobsJobConfig : TeaModel {
                    /// <summary>
                    /// <para>The source directory node synchronization configuration.</para>
                    /// </summary>
                    [NameInMap("NodeSync")]
                    [Validation(Required=false)]
                    public ListContextDatabaseSyncJobsResponseBodyDataJobsJobConfigNodeSync NodeSync { get; set; }
                    public class ListContextDatabaseSyncJobsResponseBodyDataJobsJobConfigNodeSync : TeaModel {
                        /// <summary>
                        /// <para>The source deletion policy. Valid values:</para>
                        /// <list type="bullet">
                        /// <item><description>keep: Retains the content on the target side after the source node is deleted.</description></item>
                        /// <item><description>delete-confirmed: Synchronously deletes the corresponding content on the target side after confirming that the source is deleted.</description></item>
                        /// </list>
                        /// 
                        /// <b>Example:</b>
                        /// <para>keep</para>
                        /// </summary>
                        [NameInMap("SourceDeletion")]
                        [Validation(Required=false)]
                        public string SourceDeletion { get; set; }

                        /// <summary>
                        /// <para>The structure conflict policy on the target side. Valid values:</para>
                        /// <list type="bullet">
                        /// <item><description>preserve-user: Retains the node names or locations modified by users on the target side and does not overwrite them with source values.</description></item>
                        /// <item><description>source-wins: Overwrites target values with source values.</description></item>
                        /// </list>
                        /// 
                        /// <b>Example:</b>
                        /// <para>preserve-user</para>
                        /// </summary>
                        [NameInMap("StructureConflict")]
                        [Validation(Required=false)]
                        public string StructureConflict { get; set; }

                        /// <summary>
                        /// <para>The directory structure mode. Valid values:</para>
                        /// <list type="bullet">
                        /// <item><description>flat: Does not retain the source directory hierarchy. Documents are directly written to the target knowledge base.</description></item>
                        /// <item><description>source-tree: Creates a folder hierarchy in the target knowledge base based on the source directory structure.</description></item>
                        /// </list>
                        /// 
                        /// <b>Example:</b>
                        /// <para>source-tree</para>
                        /// </summary>
                        [NameInMap("StructureMode")]
                        [Validation(Required=false)]
                        public string StructureMode { get; set; }

                    }

                }

                /// <summary>
                /// <para>The target knowledge base ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>kb-as1llqmkol****</para>
                /// </summary>
                [NameInMap("KnowledgeBaseId")]
                [Validation(Required=false)]
                public string KnowledgeBaseId { get; set; }

                /// <summary>
                /// <para>The complete metadata mapping that finally takes effect for the job, which is the result of merging the source default mapping and the custom mapping. It is a JSON string where keys are metadata field names.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;Source platform&quot;:&quot;Feishu&quot;,&quot;create_timestamp&quot;:{&quot;from&quot;:&quot;source.sourceCreatedAt&quot;}}</para>
                /// </summary>
                [NameInMap("MetadataMapping")]
                [Validation(Required=false)]
                public string MetadataMapping { get; set; }

                /// <summary>
                /// <para>The name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>R&amp;D team document import</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The next run time.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-09-23T10:00:00+08:00</para>
                /// </summary>
                [NameInMap("NextRunAt")]
                [Validation(Required=false)]
                public string NextRunAt { get; set; }

                /// <summary>
                /// <para>The schedule type. Valid values: interval and daily-times.</para>
                /// 
                /// <b>Example:</b>
                /// <para>daily-times</para>
                /// </summary>
                [NameInMap("ScheduleType")]
                [Validation(Required=false)]
                public string ScheduleType { get; set; }

                /// <summary>
                /// <para>The data source ID, which is a system-generated UUID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>550e8400-e29b-41d4-a716-446655440000</para>
                /// </summary>
                [NameInMap("SourceId")]
                [Validation(Required=false)]
                public string SourceId { get; set; }

                /// <summary>
                /// <para>The target ID, which is a system-generated UUID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>550e8400-e29b-41d4-a716-446655440000</para>
                /// </summary>
                [NameInMap("TargetId")]
                [Validation(Required=false)]
                public string TargetId { get; set; }

            }

            /// <summary>
            /// <para>The page number, starting from 1.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Page")]
            [Validation(Required=false)]
            public int? Page { get; set; }

            /// <summary>
            /// <para>The number of entries per page.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20</para>
            /// </summary>
            [NameInMap("PageSize")]
            [Validation(Required=false)]
            public int? PageSize { get; set; }

            /// <summary>
            /// <para>The total number of entries.</para>
            /// 
            /// <b>Example:</b>
            /// <para>100</para>
            /// </summary>
            [NameInMap("Total")]
            [Validation(Required=false)]
            public int? Total { get; set; }

        }

        /// <summary>
        /// <para>The HTTP status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("HttpStatusCode")]
        [Validation(Required=false)]
        public long? HttpStatusCode { get; set; }

        /// <summary>
        /// <para>The message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Sample value</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>id-001</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful.</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
