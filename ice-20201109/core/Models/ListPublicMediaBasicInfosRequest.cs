// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class ListPublicMediaBasicInfosRequest : TeaModel {
        /// <summary>
        /// <para>The business type of the media asset. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>sticker: sticker</para>
        /// </description></item>
        /// <item><description><para>bgm: background music</para>
        /// </description></item>
        /// <item><description><para>bgi: background image</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>sticker</para>
        /// </summary>
        [NameInMap("BusinessType")]
        [Validation(Required=false)]
        public string BusinessType { get; set; }

        /// <summary>
        /// <para>Specifies whether to include basic file information in the response.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("IncludeFileBasicInfo")]
        [Validation(Required=false)]
        public bool? IncludeFileBasicInfo { get; set; }

        /// <summary>
        /// <para>The maximum number of entries to return for a single request.</para>
        /// <para>Maximum value: 100. Default value: 10.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The media asset tag. The system matches media assets based on this mediaTagId and returns all media assets that contain this tag. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>sticker: stickers<list type="bullet">
        /// <item><description>sticker-atmosphere: atmosphere</description></item>
        /// <item><description>sticker-bubble: bubble</description></item>
        /// <item><description>sticker-cute: cute</description></item>
        /// <item><description>sticker-daily: daily</description></item>
        /// <item><description>sticker-expression: expression</description></item>
        /// <item><description>sticker-gif: GIF</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>bgm: background music<list type="bullet">
        /// <item><description>bgm-romantic: romantic</description></item>
        /// <item><description>bgm-cuisine: cuisine</description></item>
        /// <item><description>bgm-chinese-style: Chinese style</description></item>
        /// <item><description>bgm-upbeat: upbeat</description></item>
        /// <item><description>bgm-dynamic: dynamic</description></item>
        /// <item><description>bgm-relaxing: relaxing</description></item>
        /// <item><description>bgm-quirky: quirky</description></item>
        /// <item><description>bgm-beauty: fashion and beauty</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>bgi: background images<list type="bullet">
        /// <item><description>bgi-grad: gradient background</description></item>
        /// <item><description>bgi-solid: solid color background</description></item>
        /// <item><description>bgi-pic: image background</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>sticker-atmosphere</para>
        /// </summary>
        [NameInMap("MediaTagId")]
        [Validation(Required=false)]
        public string MediaTagId { get; set; }

        /// <summary>
        /// <para>The token that indicates the position from which the next query starts. An empty value indicates that all data has been read.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pSa1SQ0wCe5pzVrQ6mWZEw==</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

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
        /// <para>The number of entries to return on each page. Default value: 10. Maximum value: 100.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

    }

}
