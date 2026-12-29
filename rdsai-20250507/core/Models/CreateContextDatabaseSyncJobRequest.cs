// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.RdsAi20250507.Models
{
    public class CreateContextDatabaseSyncJobRequest : TeaModel {
        /// <summary>
        /// <para>The idempotence token.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sync-connection-20260923-001</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The task-level custom metadata mapping, which is an optional JSON object. The key is the metadata field name of the written document, and the value is {&quot;from&quot;: &quot;<source field>&quot;}, indicating that the metadata field takes the corresponding attribute of the source document. Constants or arrays are not supported. Currently referable source fields include source.title (title), source.origin (source platform), source.sourceCreatedAt (source creation time), and source.sourceUpdatedAt (source update time), subject to the fields actually declared by the source plugin. A maximum of 32 keys are allowed, and the key length cannot exceed 64 characters. System-reserved keys (source_type, content_hash, snapshot_id, toc_path, source_url) cannot be used. The custom mapping takes effect after being merged with the source default mapping, and the custom mapping prevails for the same key. The final effective complete mapping can be viewed through the MetadataMapping returned by the query API. If the mapping is invalid, InvalidParameter is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Document title&quot;:{&quot;from&quot;:&quot;source.title&quot;}}</para>
        /// </summary>
        [NameInMap("CustomMetadataMapping")]
        [Validation(Required=false)]
        public Dictionary<string, object> CustomMetadataMapping { get; set; }

        /// <summary>
        /// <para>The filter conditions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;include&quot;:[&quot;/R&amp;D documents/<b>&quot;],&quot;exclude&quot;:[&quot;/Archived documents/</b>&quot;],&quot;excludedDocumentIds&quot;:[],&quot;sizeLimit&quot;:2147483648,&quot;typeAllowlist&quot;:[&quot;docx&quot;,&quot;pdf&quot;]}</para>
        /// </summary>
        [NameInMap("Filters")]
        [Validation(Required=false)]
        public Dictionary<string, object> Filters { get; set; }

        /// <summary>
        /// <para>The task configuration, which is an optional JSON object. Currently, only the nodeSync (source directory node synchronization) field is supported. The structure is {&quot;nodeSync&quot;: {&quot;structureMode&quot;: ..., &quot;structureConflict&quot;: ..., &quot;sourceDeletion&quot;: ...}}. All three sub-fields are optional and take default values when omitted. structureMode specifies the directory structure mode. flat (default) does not retain the source directory hierarchy, and documents are written directly to the target knowledge base. source-tree creates a folder hierarchy in the target knowledge base according to the source directory structure and attaches documents, which requires source plugin support. structureConflict specifies the target-side structure conflict policy and takes effect only under source-tree. preserve-user (default) retains the node names or locations modified by the user on the target side without overwriting them with source values. source-wins overwrites the names and locations on the target side based on the source. sourceDeletion specifies the source deletion policy. keep (default) retains the target-side content after the source node is deleted. delete-confirmed synchronously deletes the corresponding content on the target side after confirming that the source node is deleted, which requires source plugin support. If the structure is invalid, contains fields other than nodeSync, the values are out of the optional range, or the source plugin does not support the selected mode, InvalidParameter is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;nodeSync&quot;:{&quot;structureMode&quot;:&quot;source-tree&quot;,&quot;structureConflict&quot;:&quot;preserve-user&quot;,&quot;sourceDeletion&quot;:&quot;keep&quot;}}</para>
        /// </summary>
        [NameInMap("JobConfig")]
        [Validation(Required=false)]
        public Dictionary<string, object> JobConfig { get; set; }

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
        /// <para>The name.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>R&amp;D team document import</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The data source ID, which is a system-generated UUID.</para>
        /// <para>This parameter is required.</para>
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

        /// <summary>
        /// <para>The target knowledge base ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>id-001</para>
        /// </summary>
        [NameInMap("TargetKnowledgeBaseId")]
        [Validation(Required=false)]
        public string TargetKnowledgeBaseId { get; set; }

        /// <summary>
        /// <para>The target knowledge base name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Sample name</para>
        /// </summary>
        [NameInMap("TargetKnowledgeBaseName")]
        [Validation(Required=false)]
        public string TargetKnowledgeBaseName { get; set; }

        /// <summary>
        /// <para>The workspace ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ws-as1llqmkol****</para>
        /// </summary>
        [NameInMap("WorkspaceId")]
        [Validation(Required=false)]
        public string WorkspaceId { get; set; }

    }

}
