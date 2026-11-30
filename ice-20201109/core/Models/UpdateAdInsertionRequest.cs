// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class UpdateAdInsertionRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to pass through ad markers. Valid values: ON and OFF. Default value: OFF.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ON</para>
        /// </summary>
        [NameInMap("AdMarkerPassthrough")]
        [Validation(Required=false)]
        public string AdMarkerPassthrough { get; set; }

        /// <summary>
        /// <para>The URL of the ad decision server. HTTP and HTTPS protocols are supported. The maximum length is 2,048 characters.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="http://ads.com/ad1?param1=%5Bpalyer_params.p1%5D">http://ads.com/ad1?param1=[palyer_params.p1]</a></para>
        /// </summary>
        [NameInMap("AdsUrl")]
        [Validation(Required=false)]
        public string AdsUrl { get; set; }

        /// <summary>
        /// <para>The CDN prefix for ad segments. HTTP and HTTPS protocols are supported. The maximum length is 512 characters.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="http://cdn.com/">http://cdn.com/</a></para>
        /// </summary>
        [NameInMap("CdnAdSegmentUrlPrefix")]
        [Validation(Required=false)]
        public string CdnAdSegmentUrlPrefix { get; set; }

        /// <summary>
        /// <para>The CDN prefix for video content segments. HTTP and HTTPS protocols are supported. The maximum length is 512 characters.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="http://cdn.com/">http://cdn.com/</a></para>
        /// </summary>
        [NameInMap("CdnContentSegmentUrlPrefix")]
        [Validation(Required=false)]
        public string CdnContentSegmentUrlPrefix { get; set; }

        /// <summary>
        /// <para>The aliases for dynamic configurations. The value is a JSON string. You can add up to 20 player_params.{name} entries. The name part is limited to 150 characters. Under each player_params.xxx, you can add up to 50 key-value pairs. The key is limited to 150 characters, and the value is limited to 500 characters. Example: { &quot;player_params.{name}&quot;: { &quot;{key}&quot;: &quot;{value}&quot; } }</para>
        /// 
        /// <b>Example:</b>
        /// <para>{ &quot;player_params.p1&quot;: { &quot;1&quot;: &quot;abc&quot; } }</para>
        /// </summary>
        [NameInMap("ConfigAliases")]
        [Validation(Required=false)]
        public string ConfigAliases { get; set; }

        /// <summary>
        /// <para>The prefix of the content URL. HTTP and HTTPS protocols are supported. The maximum length is 512 characters.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://source.com/">https://source.com/</a></para>
        /// </summary>
        [NameInMap("ContentUrlPrefix")]
        [Validation(Required=false)]
        public string ContentUrlPrefix { get; set; }

        /// <summary>
        /// <para>The name of the configuration. This parameter cannot be modified.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>my_ad</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The threshold for personalization configuration, in seconds. Default value: 8.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5</para>
        /// </summary>
        [NameInMap("PersonalizationThreshold")]
        [Validation(Required=false)]
        public int? PersonalizationThreshold { get; set; }

        /// <summary>
        /// <para>The URL of the slate ad. HTTP and HTTPS protocols are supported. Only MP4 files (.mp4) are supported. The maximum length is 2,048 characters.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="http://storage.com/slate1.mp4">http://storage.com/slate1.mp4</a></para>
        /// </summary>
        [NameInMap("SlateAdUrl")]
        [Validation(Required=false)]
        public string SlateAdUrl { get; set; }

    }

}
