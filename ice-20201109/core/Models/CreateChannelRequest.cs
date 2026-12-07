// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class CreateChannelRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to enable access control.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("AccessPolicy")]
        [Validation(Required=false)]
        public bool? AccessPolicy { get; set; }

        /// <summary>
        /// <para>The access token for the channel.</para>
        /// 
        /// <b>Example:</b>
        /// <para><b><b>12e8864746a0a398</b></b></para>
        /// </summary>
        [NameInMap("AccessToken")]
        [Validation(Required=false)]
        public string AccessToken { get; set; }

        /// <summary>
        /// <para>The name of the channel.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>MyChannel</para>
        /// </summary>
        [NameInMap("ChannelName")]
        [Validation(Required=false)]
        public string ChannelName { get; set; }

        /// <summary>
        /// <para>The tier of the channel.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>basic</para>
        /// </summary>
        [NameInMap("ChannelTier")]
        [Validation(Required=false)]
        public string ChannelTier { get; set; }

        /// <summary>
        /// <para>The name of the filler source location.</para>
        /// 
        /// <b>Example:</b>
        /// <para>MySourceLocation</para>
        /// </summary>
        [NameInMap("FillerSourceLocationName")]
        [Validation(Required=false)]
        public string FillerSourceLocationName { get; set; }

        /// <summary>
        /// <para>The name of the filler source.</para>
        /// 
        /// <b>Example:</b>
        /// <para>FillerSource</para>
        /// </summary>
        [NameInMap("FillerSourceName")]
        [Validation(Required=false)]
        public string FillerSourceName { get; set; }

        /// <summary>
        /// <para>The output configurations of the channel.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{
        ///     &quot;ManifestName&quot;: &quot;manifest-1&quot;,
        ///     &quot;Format&quot;: &quot;HLS&quot;,
        ///     &quot;SourceGroupName&quot;: &quot;source-group-1&quot;,
        ///     &quot;ManifestSettings&quot;: {
        ///         &quot;WindowDuration&quot;: 60,
        ///         &quot;AdMarkType&quot;: &quot;Daterange&quot;
        ///     }
        /// }]</para>
        /// </summary>
        [NameInMap("OutPutConfigList")]
        [Validation(Required=false)]
        public string OutPutConfigList { get; set; }

        /// <summary>
        /// <para>The playback mode.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>loop</para>
        /// </summary>
        [NameInMap("PlaybackMode")]
        [Validation(Required=false)]
        public string PlaybackMode { get; set; }

    }

}
