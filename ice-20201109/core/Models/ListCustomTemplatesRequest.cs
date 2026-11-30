// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class ListCustomTemplatesRequest : TeaModel {
        /// <summary>
        /// <para>The template name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test-template</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The sort order. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>CreateTimeDesc: Sorts by creation time in descending order.</description></item>
        /// <item><description>CreateTimeAsc: Sorts by creation time in ascending order.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>CreateTimeDesc</para>
        /// </summary>
        [NameInMap("OrderBy")]
        [Validation(Required=false)]
        public string OrderBy { get; set; }

        /// <summary>
        /// <para>The page number.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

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
        /// <para>The template subtype ID. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>Subtypes for transcode templates:<list type="bullet">
        /// <item><description>1: Normal transcode template (Normal).</description></item>
        /// <item><description>2: Audio transcode template (AudioTranscode).</description></item>
        /// <item><description>3: Remux (Remux).</description></item>
        /// <item><description>4: Narrowband HD 1.0 (NarrowBandV1).</description></item>
        /// <item><description>5: Narrowband HD 2.0 (NarrowBandV2).</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Subtypes for snapshot templates:<list type="bullet">
        /// <item><description>1: Normal snapshot or static snapshot (Normal).</description></item>
        /// <item><description>2: Sprite snapshot (Sprite).</description></item>
        /// <item><description>3: WebVTT snapshot (WebVtt).</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Subtypes for AI content moderation templates:<list type="bullet">
        /// <item><description>1: Video moderation (Video).</description></item>
        /// <item><description>2: Audio moderation (Audio).</description></item>
        /// <item><description>3: Image moderation (Image).</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Subtypes for AI intelligent erasure templates:<list type="bullet">
        /// <item><description>1: Logo erasure (VideoDelogo).</description></item>
        /// <item><description>2: Subtitle erasure (VideoDetext).</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("Subtype")]
        [Validation(Required=false)]
        public string Subtype { get; set; }

        /// <summary>
        /// <para>The template ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para><b><b>96e8864746a0b6f3</b></b></para>
        /// </summary>
        [NameInMap("TemplateId")]
        [Validation(Required=false)]
        public string TemplateId { get; set; }

        /// <summary>
        /// <para>The templatetype. Separate multiple values with commas. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>1: Transcode template.</description></item>
        /// <item><description>2: Snapshot template.</description></item>
        /// <item><description>3: Animated image template.</description></item>
        /// <item><description>4: Image watermark template.</description></item>
        /// <item><description>5: Text watermark template.</description></item>
        /// <item><description>6: Subtitle template.</description></item>
        /// <item><description>7: AI content moderation.</description></item>
        /// <item><description>8: AI intelligent cover.</description></item>
        /// <item><description>9: AI intelligent erasure.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("Type")]
        [Validation(Required=false)]
        public string Type { get; set; }

    }

}
