// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Polardb20170801.Models
{
    public class UpdateKnowledgeBaseShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The JSON string array of PAS administrator account external IDs. The entire list is replaced when this parameter is provided, and the original list is retained when this parameter is omitted. An empty array [] clears explicit administrators without changing the owner of the personal knowledge base. Requires PolarRAG 1.0.13 or later.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;alice&quot;]</para>
        /// </summary>
        [NameInMap("Administrators")]
        [Validation(Required=false)]
        public string Administrators { get; set; }

        /// <summary>
        /// <para>The description of the knowledge base.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test desc</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>Specifies whether to inherit the space chunking strategy. Set this parameter to true to resume inheriting the space chunking strategy. In this case, you cannot specify ShardingStrategyConfig at the same time. If you explicitly set this parameter to false, you must specify ShardingStrategyConfig at the same time. Requires PolarRAG 1.0.16 or later.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("InheritSpaceStrategy")]
        [Validation(Required=false)]
        public bool? InheritSpaceStrategy { get; set; }

        /// <summary>
        /// <para>The ID of the knowledge base to update. You can obtain the ID from the response of the CreateKnowledgeBase operation.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pkb-xxxxx</para>
        /// </summary>
        [NameInMap("KnowledgeBaseId")]
        [Validation(Required=false)]
        public string KnowledgeBaseId { get; set; }

        /// <summary>
        /// <para>The name of the knowledge base.</para>
        /// 
        /// <b>Example:</b>
        /// <para>testName</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The region ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-beijing</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The search mode. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>balanced: Balanced mode. This is the default value.</description></item>
        /// <item><description>precise: Precise mode.</description></item>
        /// <item><description>semantic: Semantic mode.</description></item>
        /// <item><description>knn: KNN mode.</description></item>
        /// <item><description>rrf: RRF fusion.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>balanced</para>
        /// </summary>
        [NameInMap("SearchMode")]
        [Validation(Required=false)]
        public string SearchMode { get; set; }

        /// <summary>
        /// <para>The default chunking strategy configuration for the knowledge base. If this parameter and InheritSpaceStrategy are omitted, the existing chunking strategy is retained. Simple strategies and composite strategies that match by content type are supported. Requires PolarRAG 1.0.16 or later.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;DefaultStrategy&quot;:{&quot;Type&quot;:&quot;hybrid&quot;}}</para>
        /// </summary>
        [NameInMap("ShardingStrategyConfig")]
        [Validation(Required=false)]
        public string ShardingStrategyConfigShrink { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable source deletion synchronization.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("SourceDeleteSyncEnabled")]
        [Validation(Required=false)]
        public bool? SourceDeleteSyncEnabled { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable staging review. After this feature is enabled, newly uploaded and synchronized documents can be retrieved only after they are reviewed and published. An administrator is required. Requires PolarRAG 1.0.15 or later.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("StagingEnabled")]
        [Validation(Required=false)]
        public bool? StagingEnabled { get; set; }

    }

}
