// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ObserveGroupDiscoverRulesPreview : TeaModel {
        /// <summary>
        /// <para>本次预览使用的全局关联目录版本。</para>
        /// 
        /// <b>Example:</b>
        /// <para>03ac8b5b92cb9c2675119d64c31d2520c069647aa9b88979df1bb115472c02b4</para>
        /// </summary>
        [NameInMap("catalogRevision")]
        [Validation(Required=false)]
        public string CatalogRevision { get; set; }

        /// <summary>
        /// <para>本页返回实体数量。</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("count")]
        [Validation(Required=false)]
        public int? Count { get; set; }

        /// <summary>
        /// <para>按实体类型统计的主实体、关联子实体及总数。</para>
        /// </summary>
        [NameInMap("entitySummaries")]
        [Validation(Required=false)]
        public List<ObserveGroupEntitySummary> EntitySummaries { get; set; }

        /// <summary>
        /// <para>经实体角色、类型与关键词过滤后的总数。</para>
        /// 
        /// <b>Example:</b>
        /// <para>12</para>
        /// </summary>
        [NameInMap("filteredCount")]
        [Validation(Required=false)]
        public int? FilteredCount { get; set; }

        /// <summary>
        /// <para>本页匹配实体列表。</para>
        /// </summary>
        [NameInMap("instances")]
        [Validation(Required=false)]
        public List<ObserveGroupInstance> Instances { get; set; }

        /// <summary>
        /// <para>去重后的主实体数量。</para>
        /// 
        /// <b>Example:</b>
        /// <para>3</para>
        /// </summary>
        [NameInMap("mainCount")]
        [Validation(Required=false)]
        public long? MainCount { get; set; }

        /// <summary>
        /// <para>本页最多返回实体数量。</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>下一页令牌，空表示无下一页。</para>
        /// 
        /// <b>Example:</b>
        /// <para>eyJvZmZzZXQiOjEwLCJyZXF1ZXN0SGFzaCI6IjAzYWM4YjViOTJjYjljMjY3NTExOWQ2NGMzMWQyNTIwYzA2OTY0N2FhOWI4ODk3OWRmMWJiMTE1NDcyYzAyYjQifQ==</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>去重后的关联子实体数量。</para>
        /// 
        /// <b>Example:</b>
        /// <para>9</para>
        /// </summary>
        [NameInMap("relatedCount")]
        [Validation(Required=false)]
        public long? RelatedCount { get; set; }

        /// <summary>
        /// <para>按规则分别统计的主实体、关联子实体及总数。</para>
        /// </summary>
        [NameInMap("ruleCounts")]
        [Validation(Required=false)]
        public List<ObserveGroupRuleCount> RuleCounts { get; set; }

        /// <summary>
        /// <para>去重后的实体总数。</para>
        /// 
        /// <b>Example:</b>
        /// <para>12</para>
        /// </summary>
        [NameInMap("totalCount")]
        [Validation(Required=false)]
        public long? TotalCount { get; set; }

    }

}
