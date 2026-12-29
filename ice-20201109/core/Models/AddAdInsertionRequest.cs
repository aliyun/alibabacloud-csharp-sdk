// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class AddAdInsertionRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether ad marker passthrough is enabled. Valid values: ON and OFF. Default value: OFF.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ON</para>
        /// </summary>
        [NameInMap("AdMarkerPassthrough")]
        [Validation(Required=false)]
        public string AdMarkerPassthrough { get; set; }

        /// <summary>
        /// <para>The ad decision server URL. It supports the HTTP and HTTPS protocols and can be up to 2,048 characters in length.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="http://ads.com/ad1?param1=%5Bpalyer_params.p1%5D">http://ads.com/ad1?param1=[palyer_params.p1]</a></para>
        /// </summary>
        [NameInMap("AdsUrl")]
        [Validation(Required=false)]
        public string AdsUrl { get; set; }

        /// <summary>
        /// <para>The CDN prefix for ad segments. It supports the HTTP and HTTPS protocols and can be up to 512 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="http://cdn.com/">http://cdn.com/</a></para>
        /// </summary>
        [NameInMap("CdnAdSegmentUrlPrefix")]
        [Validation(Required=false)]
        public string CdnAdSegmentUrlPrefix { get; set; }

        /// <summary>
        /// <para>The CDN prefix for video content segments. It supports the HTTP and HTTPS protocols and can be up to 512 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="http://cdn.com/">http://cdn.com/</a></para>
        /// </summary>
        [NameInMap("CdnContentSegmentUrlPrefix")]
        [Validation(Required=false)]
        public string CdnContentSegmentUrlPrefix { get; set; }

        /// <summary>
        /// <para>The client token that is used to ensure idempotency. Each submission must use a unique token to prevent duplicate form submissions. It can be up to 200 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para><b><b>0311a423d11a5f7dee713535</b></b></para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The dynamic configuration aliases. This parameter is a JSON string. You can add up to 20 player_params.{name} entries. The name part can be up to 150 characters in length. Under each player_params.xxx, you can add up to 50 key-value pairs. The key can be up to 150 characters in length, and the value can be up to 500 characters in length. Example:
        /// {
        ///   &quot;player_params.{name}&quot;: {
        ///     &quot;{key}&quot;: &quot;{value}&quot;
        ///   }
        /// }</para>
        /// 
        /// <b>Example:</b>
        /// <para>{ &quot;player_params.p1&quot;: { &quot;1&quot;: &quot;abc&quot; } }</para>
        /// </summary>
        [NameInMap("ConfigAliases")]
        [Validation(Required=false)]
        public string ConfigAliases { get; set; }

        /// <summary>
        /// <para>The content URL prefix. It supports the HTTP and HTTPS protocols and can be up to 512 characters in length.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://source.com/">https://source.com/</a></para>
        /// </summary>
        [NameInMap("ContentUrlPrefix")]
        [Validation(Required=false)]
        public string ContentUrlPrefix { get; set; }

        /// <summary>
        /// <para>The configuration name. The name must be unique within the same account. It can be up to 128 characters in length and can contain only letters, digits, underscores (_), and hyphens (-).</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>my_ad</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The personalization configuration threshold. Unit: seconds. Default value: 8.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5</para>
        /// </summary>
        [NameInMap("PersonalizationThreshold")]
        [Validation(Required=false)]
        public int? PersonalizationThreshold { get; set; }

        /// <summary>
        /// <para>The slate ad URL. It supports the HTTP and HTTPS protocols and only MP4 files (.mp4). It can be up to 2,048 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="http://storage.com/slate1.mp4">http://storage.com/slate1.mp4</a></para>
        /// </summary>
        [NameInMap("SlateAdUrl")]
        [Validation(Required=false)]
        public string SlateAdUrl { get; set; }

    }

}
