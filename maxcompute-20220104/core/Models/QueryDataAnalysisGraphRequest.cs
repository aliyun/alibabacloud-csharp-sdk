// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class QueryDataAnalysisGraphRequest : TeaModel {
        /// <summary>
        /// <para>The data source ID. The value must be 1 to 256 characters in length. This parameter is required for full graph queries. For incremental operations, only the global and datasources operations support this parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ds-01J5ZKQ8M7N2P4R6</para>
        /// </summary>
        [NameInMap("datasourceId")]
        [Validation(Required=false)]
        public string DatasourceId { get; set; }

        /// <summary>
        /// <para>The data source name filter. The value can be up to 500 characters in length. This parameter is used for the datasources operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Sales data source</para>
        /// </summary>
        [NameInMap("datasourceName")]
        [Validation(Required=false)]
        public string DatasourceName { get; set; }

        /// <summary>
        /// <para>The data source type filter. The value can be up to 128 characters in length. This parameter is used for the datasources operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>maxcompute</para>
        /// </summary>
        [NameInMap("datasourceType")]
        [Validation(Required=false)]
        public string DatasourceType { get; set; }

        /// <summary>
        /// <para>The expansion direction. Valid values: in (inbound edge), out (outbound edge, default value), up (upward), and down (downward). This parameter is used for the expandLayer operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>out</para>
        /// </summary>
        [NameInMap("direction")]
        [Validation(Required=false)]
        public string Direction { get; set; }

        /// <summary>
        /// <para>The business domain name. The value can be up to 500 characters in length. This parameter is required for the domain operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Sales domain</para>
        /// </summary>
        [NameInMap("domain")]
        [Validation(Required=false)]
        public string Domain { get; set; }

        /// <summary>
        /// <para>Specifies whether to return only the root nodes of the business domain. Valid values: true and false. The default value for full graph queries is false.</para>
        /// </summary>
        [NameInMap("domainRootsOnly")]
        [Validation(Required=false)]
        public bool? DomainRootsOnly { get; set; }

        /// <summary>
        /// <para>The number of hops for subgraph expansion. Valid values: 1 to 3. Default value: 1. This parameter is used for the searchSubgraph operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("hops")]
        [Validation(Required=false)]
        public int? Hops { get; set; }

        /// <summary>
        /// <para>The node key. The value can be up to 2,000 characters in length. This parameter is required for the node, crossGraph, expandNode, and expandLayer operations.</para>
        /// 
        /// <b>Example:</b>
        /// <para>metadata/odps_project/sales_orders</para>
        /// </summary>
        [NameInMap("key")]
        [Validation(Required=false)]
        public string Key { get; set; }

        /// <summary>
        /// <para>The node label filter. The value must be 1 to 128 characters in length. This parameter is used for the expandNode operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>table</para>
        /// </summary>
        [NameInMap("label")]
        [Validation(Required=false)]
        public string Label { get; set; }

        /// <summary>
        /// <para>The maximum number of entries to return. Valid values: 1 to 2000. The limit varies by operation: the maximum value for the search operation is 100 (default value: 100), the maximum value for the searchSubgraph operation is 200 (default value: 100), the maximum value for the crossGraph operation is 500 (default value: 500), and the default value for the expandNode and expandLayer operations is 500.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100</para>
        /// </summary>
        [NameInMap("limit")]
        [Validation(Required=false)]
        public int? Limit { get; set; }

        /// <summary>
        /// <para>The match mode. Valid values: exact (exact match, default value) and fuzzy (fuzzy match). This parameter is used for the searchSubgraph operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>exact</para>
        /// </summary>
        [NameInMap("matchMode")]
        [Validation(Required=false)]
        public string MatchMode { get; set; }

        /// <summary>
        /// <para>The maximum number of edges to return. Valid values: 1 to 20000. The default value for full graph queries is 3000.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3000</para>
        /// </summary>
        [NameInMap("maxEdges")]
        [Validation(Required=false)]
        public int? MaxEdges { get; set; }

        /// <summary>
        /// <para>The maximum number of nodes to return. Valid values: 1 to 50000. The default value for full graph queries is 800. For the domain operation, the maximum value is 2000, and the default value is 1000.</para>
        /// 
        /// <b>Example:</b>
        /// <para>800</para>
        /// </summary>
        [NameInMap("maxNodes")]
        [Validation(Required=false)]
        public int? MaxNodes { get; set; }

        /// <summary>
        /// <para>The maximum number of task root nodes. Valid values: 0 to 200. Default value: 40.</para>
        /// 
        /// <b>Example:</b>
        /// <para>40</para>
        /// </summary>
        [NameInMap("maxTaskRoots")]
        [Validation(Required=false)]
        public int? MaxTaskRoots { get; set; }

        /// <summary>
        /// <para>The type of the incremental graph operation. Valid values: global (global graph), domain (business domain graph), expandNode (expand node), expandLayer (expand by layer), search (search node), searchSubgraph (search subgraph), node (node details), crossGraph (cross-graph association), edge (edge details), schema (graph schema), domains (business domain list), and datasources (data source directory). If this parameter is not specified, the request is processed as a full graph query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>search</para>
        /// </summary>
        [NameInMap("operation")]
        [Validation(Required=false)]
        public string Operation { get; set; }

        /// <summary>
        /// <para>The page number. Valid values: 1 to 10000. Default value: 1. This parameter is used for the datasources operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("page")]
        [Validation(Required=false)]
        public int? Page { get; set; }

        /// <summary>
        /// <para>The search keyword. The value can be up to 500 characters in length. This parameter is required for the search and searchSubgraph operations.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Sales order</para>
        /// </summary>
        [NameInMap("query")]
        [Validation(Required=false)]
        public string Query { get; set; }

        /// <summary>
        /// <para>The relationship type. The value can be up to 128 characters in length. It must start with a letter and can contain letters, digits, and underscores. This parameter is required for the edge operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>REFERENCES</para>
        /// </summary>
        [NameInMap("relationType")]
        [Validation(Required=false)]
        public string RelationType { get; set; }

        /// <summary>
        /// <para>The search partition scope. Valid values: metadata (metadata), trace (trace), and knowledge (knowledge). You can specify up to three items. This parameter is used for the searchSubgraph operation. If this parameter is not specified, all partitions are used by default for the own view, and the metadata partition is used by default for the global view.</para>
        /// </summary>
        [NameInMap("scope")]
        [Validation(Required=false)]
        public List<string> Scope { get; set; }

        /// <summary>
        /// <para>The number of entries per page. Valid values: 1 to 1000. Default value: 100. This parameter is used for the datasources operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100</para>
        /// </summary>
        [NameInMap("size")]
        [Validation(Required=false)]
        public int? Size { get; set; }

        /// <summary>
        /// <para>Specifies whether to return only the skeleton graph. Valid values: true and false. The default value for full graph queries is false.</para>
        /// </summary>
        [NameInMap("skeleton")]
        [Validation(Required=false)]
        public bool? Skeleton { get; set; }

        /// <summary>
        /// <para>The source node key of the edge. The value can be up to 2,000 characters in length. This parameter is required for the edge operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>metadata/odps_project/sales_orders</para>
        /// </summary>
        [NameInMap("sourceKey")]
        [Validation(Required=false)]
        public string SourceKey { get; set; }

        /// <summary>
        /// <para>The target node key of the edge. The value can be up to 2,000 characters in length. This parameter is required for the edge operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>metadata/odps_project/customers</para>
        /// </summary>
        [NameInMap("targetKey")]
        [Validation(Required=false)]
        public string TargetKey { get; set; }

        /// <summary>
        /// <para>Specifies whether to return the task root nodes. Valid values: true and false. The default value for full graph queries is true.</para>
        /// </summary>
        [NameInMap("taskRoots")]
        [Validation(Required=false)]
        public bool? TaskRoots { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable usage filtering. Valid values: true and false. This parameter is used for the global operation.</para>
        /// </summary>
        [NameInMap("usageFilter")]
        [Validation(Required=false)]
        public bool? UsageFilter { get; set; }

        /// <summary>
        /// <para>The visible scope of the graph. Valid values: global (global view, default value) and own (graph visible only to the current account).</para>
        /// 
        /// <b>Example:</b>
        /// <para>global</para>
        /// </summary>
        [NameInMap("view")]
        [Validation(Required=false)]
        public string View { get; set; }

        /// <summary>
        /// <para>The partition filter. Valid values: metadata (metadata), trace (trace), and knowledge (knowledge). This parameter is used for the expandNode operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>metadata</para>
        /// </summary>
        [NameInMap("zone")]
        [Validation(Required=false)]
        public string Zone { get; set; }

        /// <summary>
        /// <para>The partition mode. Valid values: all (all partitions, default value), metadata (metadata), trace (trace), and knowledge (knowledge). This parameter is used for full graph queries and the global operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>all</para>
        /// </summary>
        [NameInMap("zoneMode")]
        [Validation(Required=false)]
        public string ZoneMode { get; set; }

    }

}
