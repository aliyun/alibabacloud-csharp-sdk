// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class ListLiveTranscodeTemplatesRequest : TeaModel {
        /// <summary>
        /// <para>The template category. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>system: System.</description></item>
        /// <item><description>customized: Custom.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>customized</para>
        /// </summary>
        [NameInMap("Category")]
        [Validation(Required=false)]
        public string Category { get; set; }

        /// <summary>
        /// <para>The search keyword. You can search by template ID or name. Fuzzy match is supported for template names.</para>
        /// 
        /// <b>Example:</b>
        /// <para>my_template</para>
        /// </summary>
        [NameInMap("KeyWord")]
        [Validation(Required=false)]
        public string KeyWord { get; set; }

        /// <summary>
        /// <para>The page number. Default value: 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNo")]
        [Validation(Required=false)]
        public int? PageNo { get; set; }

        /// <summary>
        /// <para>The number of entries per page. Default value: 10. Maximum value: 100.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The sort order. The results are sorted by creation time. Default value: desc. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>asc: Ascending.</description></item>
        /// <item><description>desc: Descending.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>asc</para>
        /// </summary>
        [NameInMap("SortBy")]
        [Validation(Required=false)]
        public string SortBy { get; set; }

        /// <summary>
        /// <para>The template type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>normal: Standard.</description></item>
        /// <item><description>narrow-band: Narrowband HD.</description></item>
        /// <item><description>audio-only: Audio-only.</description></item>
        /// <item><description>origin: Original quality.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>normal</para>
        /// </summary>
        [NameInMap("Type")]
        [Validation(Required=false)]
        public string Type { get; set; }

        /// <summary>
        /// <para>The video codec. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>H.264</description></item>
        /// <item><description>H.265</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>H.264</para>
        /// </summary>
        [NameInMap("VideoCodec")]
        [Validation(Required=false)]
        public string VideoCodec { get; set; }

    }

}
