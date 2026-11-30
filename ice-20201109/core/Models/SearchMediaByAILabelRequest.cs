// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class SearchMediaByAILabelRequest : TeaModel {
        /// <summary>
        /// <para>The custom filters. The value is a JSON string. Supported fields include the integer field intField1 and the string fields strField1 and strField2. You can select at most one matching method for the same field. Filters for different fields use the AND logical operator.</para>
        /// <list type="bullet">
        /// <item><description>Exact match, such as {&quot;intField1&quot;:12,&quot;strField1&quot;:&quot;abc&quot;}.</description></item>
        /// <item><description>Multi-value match, such as {&quot;intField1&quot;:[12,13],&quot;strField1&quot;:[&quot;abc&quot;,&quot;cd&quot;]}.</description></item>
        /// <item><description>Range match, such as {&quot;intField1&quot;:{&quot;gte&quot;:12,&quot;lte&quot;:13}}.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;intField1&quot;:{&quot;gte&quot;:12,&quot;lte&quot;:13},&quot;strField2&quot;:[&quot;cd&quot;,&quot;de&quot;],&quot;strField1&quot;:&quot;abc&quot;}</para>
        /// </summary>
        [NameInMap("CustomFilters")]
        [Validation(Required=false)]
        public string CustomFilters { get; set; }

        /// <summary>
        /// <para>The matching mode. Default value: fuzzy. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>fuzzy: Fuzzy match.</description></item>
        /// <item><description>precise: Exact match. This mode takes effect only for newly added media assets.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>fuzzy</para>
        /// </summary>
        [NameInMap("MatchingMode")]
        [Validation(Required=false)]
        public string MatchingMode { get; set; }

        /// <summary>
        /// <para>The media asset ID. This parameter is required for fine search.</para>
        /// 
        /// <b>Example:</b>
        /// <para><b><b>c469e944b5a856828dc2</b></b></para>
        /// </summary>
        [NameInMap("MediaId")]
        [Validation(Required=false)]
        public string MediaId { get; set; }

        /// <summary>
        /// <para>The media asset type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>image: Image.</description></item>
        /// <item><description>video: Video.</description></item>
        /// <item><description>audio: Audio.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>video</para>
        /// </summary>
        [NameInMap("MediaType")]
        [Validation(Required=false)]
        public string MediaType { get; set; }

        /// <summary>
        /// <para>The multimodal search type. Default value: FullSearch. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>PersonName: Search by person name.</description></item>
        /// <item><description>Ocr: Search by subtitle.</description></item>
        /// <item><description>AiCategory: Search by AI categorization.</description></item>
        /// <item><description>FullSearch: full text search.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Ocr</para>
        /// </summary>
        [NameInMap("MultimodalSearchType")]
        [Validation(Required=false)]
        public string MultimodalSearchType { get; set; }

        /// <summary>
        /// <para>The namespace.</para>
        /// 
        /// <b>Example:</b>
        /// <para>name-1</para>
        /// </summary>
        [NameInMap("Namespace")]
        [Validation(Required=false)]
        public string Namespace { get; set; }

        /// <summary>
        /// <para>The current page number. Default value: 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNo")]
        [Validation(Required=false)]
        public int? PageNo { get; set; }

        /// <summary>
        /// <para>The number of entries to return on each page. Default value: 10. Maximum value: 50.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The name of the search library.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test-1</para>
        /// </summary>
        [NameInMap("SearchLibName")]
        [Validation(Required=false)]
        public string SearchLibName { get; set; }

        /// <summary>
        /// <para>The sorting method for query results. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>CreationTime:Desc: Sorts by creation time in descending order. This is the default value.</description></item>
        /// <item><description>CreationTime:Asc: Sorts by creation time in ascending order.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>CreationTime:Desc</para>
        /// </summary>
        [NameInMap("SortBy")]
        [Validation(Required=false)]
        public string SortBy { get; set; }

        /// <summary>
        /// <para>Specifies whether to perform a fine search. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: Performs a fine search.</description></item>
        /// <item><description>false: Performs a coarse search.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("SpecificSearch")]
        [Validation(Required=false)]
        public bool? SpecificSearch { get; set; }

        /// <summary>
        /// <para>The search content.</para>
        /// 
        /// <b>Example:</b>
        /// <para>kite</para>
        /// </summary>
        [NameInMap("Text")]
        [Validation(Required=false)]
        public string Text { get; set; }

        /// <summary>
        /// <para>The creation time. The value is a timestamp in milliseconds. gte indicates greater than or equal to, and lte indicates less than or equal to.</para>
        /// <list type="bullet">
        /// <item><description>Range match, such as {&quot;gte&quot;:1761205662998,&quot;lte&quot;:1771205662998}.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;gte&quot;:1761205662998,&quot;lte&quot;:1771205662998}</para>
        /// </summary>
        [NameInMap("UtcCreate")]
        [Validation(Required=false)]
        public string UtcCreate { get; set; }

    }

}
