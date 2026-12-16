// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class CreateKnowledgeBaseBuildTaskResponseBody : TeaModel {
        /// <summary>
        /// <para>The business error code. You can use this code to determine the error type when the request fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>InvalidParameter</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The business data returned when the request is successful.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public CreateKnowledgeBaseBuildTaskResponseBodyData Data { get; set; }
        public class CreateKnowledgeBaseBuildTaskResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The content language selected when the task was created. This field is optional.</para>
            /// 
            /// <b>Example:</b>
            /// <para>zh-CN</para>
            /// </summary>
            [NameInMap("ContentLocale")]
            [Validation(Required=false)]
            public string ContentLocale { get; set; }

            /// <summary>
            /// <para>The creation time. The value is a UNIX timestamp in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1790200000000</para>
            /// </summary>
            [NameInMap("CreateTime")]
            [Validation(Required=false)]
            public long? CreateTime { get; set; }

            /// <summary>
            /// <para>The description of the task. This parameter is optional.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Sales metrics and policy documents</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The input scope specified based on the task type.</para>
            /// </summary>
            [NameInMap("Input")]
            [Validation(Required=false)]
            public CreateKnowledgeBaseBuildTaskResponseBodyDataInput Input { get; set; }
            public class CreateKnowledgeBaseBuildTaskResponseBodyDataInput : TeaModel {
                /// <summary>
                /// <para>The Data Map entities, such as databases, schemas, and tables, selected for data asset-scoped building. The list cannot be empty and must contain unique values.</para>
                /// </summary>
                [NameInMap("Entities")]
                [Validation(Required=false)]
                public List<CreateKnowledgeBaseBuildTaskResponseBodyDataInputEntities> Entities { get; set; }
                public class CreateKnowledgeBaseBuildTaskResponseBodyDataInputEntities : TeaModel {
                    /// <summary>
                    /// <para>The metadata entity ID returned by Data Map. The client must pass this ID as is and must not concatenate database, schema, or table identifiers.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>maxcompute-table:::project_name:schema_name:table_name</para>
                    /// </summary>
                    [NameInMap("EntityId")]
                    [Validation(Required=false)]
                    public string EntityId { get; set; }

                    /// <summary>
                    /// <para>The entity level, such as DATABASE, SCHEMA, or TABLE. The server verifies this value by using the Data Map identity. The presence of an enumerated value does not guarantee that all engines support it.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>TABLE</para>
                    /// </summary>
                    [NameInMap("EntityType")]
                    [Validation(Required=false)]
                    public string EntityType { get; set; }

                }

                /// <summary>
                /// <para>The IDs of the knowledge objects. This parameter is required, cannot be empty, and must contain unique values when building from document objects in the current knowledge base. Each item is the KnowledgeObjectId of a DOCUMENT type object in the current knowledge base. This parameter cannot be mixed with SourceIds for external connector synchronization scopes.</para>
                /// </summary>
                [NameInMap("KnowledgeObjectIds")]
                [Validation(Required=false)]
                public List<string> KnowledgeObjectIds { get; set; }

                /// <summary>
                /// <para>The IDs of the DataWorks workspaces selected for workspace-scoped building. The list cannot be empty and must contain unique values.</para>
                /// </summary>
                [NameInMap("ProjectIds")]
                [Validation(Required=false)]
                public List<long?> ProjectIds { get; set; }

                /// <summary>
                /// <para>The IDs of the registered sources in the current knowledge base. The list must contain unique values. Whether this parameter is required and the allowed source types depend on the task input scenario. For more information, see the following table.</para>
                /// </summary>
                [NameInMap("SourceIds")]
                [Validation(Required=false)]
                public List<string> SourceIds { get; set; }

                /// <summary>
                /// <para>The YAML upload session ID in the current knowledge base used for SEMANTIC_MODEL import tasks. This ID is bound when the task is created and cannot be mixed with other input scopes.</para>
                /// 
                /// <b>Example:</b>
                /// <para>upload-yaml-001</para>
                /// </summary>
                [NameInMap("YamlUploadId")]
                [Validation(Required=false)]
                public string YamlUploadId { get; set; }

            }

            /// <summary>
            /// <para>The ID of the knowledge base that the task belongs to.</para>
            /// 
            /// <b>Example:</b>
            /// <para>12345678-1234-4234-8234-123456789abc</para>
            /// </summary>
            [NameInMap("KnowledgeBaseId")]
            [Validation(Required=false)]
            public string KnowledgeBaseId { get; set; }

            /// <summary>
            /// <para>The specific model ID or AUTO for tasks that require a model. If this parameter is omitted during creation, it is equivalent to AUTO. This parameter is not configured for tasks that do not call a model.</para>
            /// 
            /// <b>Example:</b>
            /// <para>model-001</para>
            /// </summary>
            [NameInMap("LlmModel")]
            [Validation(Required=false)]
            public string LlmModel { get; set; }

            /// <summary>
            /// <para>The time when the definition was last modified. The value is a UNIX timestamp in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1790200300000</para>
            /// </summary>
            [NameInMap("ModifyTime")]
            [Validation(Required=false)]
            public long? ModifyTime { get; set; }

            /// <summary>
            /// <para>The name of the task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Project space knowledge building</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The ID of the DataWorks workspace where the task runs. This is different from the building asset scope specified by Input.ProjectIds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>67890</para>
            /// </summary>
            [NameInMap("ProjectId")]
            [Validation(Required=false)]
            public long? ProjectId { get; set; }

            /// <summary>
            /// <para>The resource group and Builder compute specifications for running the task.</para>
            /// </summary>
            [NameInMap("RuntimeResource")]
            [Validation(Required=false)]
            public CreateKnowledgeBaseBuildTaskResponseBodyDataRuntimeResource RuntimeResource { get; set; }
            public class CreateKnowledgeBaseBuildTaskResponseBodyDataRuntimeResource : TeaModel {
                /// <summary>
                /// <para>The number of compute units (CUs) for the builder. Valid values: 4 to 16. If omitted when creating the task, the default is 4. Read operations return the effective value.</para>
                /// 
                /// <b>Example:</b>
                /// <para>4</para>
                /// </summary>
                [NameInMap("Cu")]
                [Validation(Required=false)]
                public int? Cu { get; set; }

                /// <summary>
                /// <para>The ID of the DataWorks resource group used by the actual Builder nodes. The server verifies that the resource group is available in the workspace corresponding to the top-level ProjectId of the task.</para>
                /// 
                /// <b>Example:</b>
                /// <para>rg-001</para>
                /// </summary>
                [NameInMap("ResourceGroupId")]
                [Validation(Required=false)]
                public string ResourceGroupId { get; set; }

            }

            /// <summary>
            /// <para>The stable ID of the task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10001</para>
            /// </summary>
            [NameInMap("TaskId")]
            [Validation(Required=false)]
            public string TaskId { get; set; }

            /// <summary>
            /// <para>The manual or periodic trigger configuration.</para>
            /// </summary>
            [NameInMap("Trigger")]
            [Validation(Required=false)]
            public CreateKnowledgeBaseBuildTaskResponseBodyDataTrigger Trigger { get; set; }
            public class CreateKnowledgeBaseBuildTaskResponseBodyDataTrigger : TeaModel {
                /// <summary>
                /// <para>The cron expression for DataWorks scheduling. This parameter is only provided when the trigger mode is PERIODIC.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0 0 2 * * ?</para>
                /// </summary>
                [NameInMap("Cron")]
                [Validation(Required=false)]
                public string Cron { get; set; }

                /// <summary>
                /// <para>Specifies whether to enable or disable automatic periodic triggering. This parameter is only provided when the trigger mode is PERIODIC and does not indicate the instance status.</para>
                /// </summary>
                [NameInMap("Enabled")]
                [Validation(Required=false)]
                public bool? Enabled { get; set; }

                /// <summary>
                /// <para>The trigger mode. Valid values: <c>MANUAL</c> and <c>PERIODIC</c>. Manual tasks do not create instances automatically.</para>
                /// 
                /// <b>Example:</b>
                /// <para>MANUAL</para>
                /// </summary>
                [NameInMap("Mode")]
                [Validation(Required=false)]
                public string Mode { get; set; }

            }

            /// <summary>
            /// <para>The task type. Valid values: PROJECT_SPACE_BUILD, SEMANTIC_GRAPH, DOCUMENT_GRAPH, DOCUMENT_SYNC, DOCUMENT_SYNC_AND_GRAPH, and SEMANTIC_MODEL. SEMANTIC_MODEL is only used for YAML import.</para>
            /// 
            /// <b>Example:</b>
            /// <para>PROJECT_SPACE_BUILD</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

        /// <summary>
        /// <para>The secure error message returned when the request fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>The request parameters are invalid</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The unique identifier of the request. You can use this ID to troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>00000000-0000-4000-8000-000000000001</para>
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
