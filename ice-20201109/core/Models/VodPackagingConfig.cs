// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class VodPackagingConfig : TeaModel {
        /// <summary>
        /// <para>The DRM encryption provider configuration.</para>
        /// </summary>
        [NameInMap("DrmProvider")]
        [Validation(Required=false)]
        public VodPackagingConfigDrmProvider DrmProvider { get; set; }
        public class VodPackagingConfigDrmProvider : TeaModel {
            /// <summary>
            /// <para>The encryption algorithm. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>AES_128</description></item>
            /// <item><description>SAMPLE_AES</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>AES_128</para>
            /// </summary>
            [NameInMap("EncryptionMethod")]
            [Validation(Required=false)]
            public string EncryptionMethod { get; set; }

            /// <summary>
            /// <para>The optional 128-bit (16-byte) hexadecimal value, represented by a 32-character string, used with the key for encrypted data blocks. If you do not specify this value, MediaPackage creates a constant initialization vector (IV). Default value: empty. If specified, the value is passed through to the provider as a constant initialization vector.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0123456789abcdef0123456789abcdef</para>
            /// </summary>
            [NameInMap("IV")]
            [Validation(Required=false)]
            public string IV { get; set; }

            /// <summary>
            /// <para>The DRM system IDs. The number of system IDs is determined by the protocol type used:</para>
            /// <list type="bullet">
            /// <item><description>DASH: up to two.</description></item>
            /// <item><description>HLS: one.</description></item>
            /// <item><description>HLS_CMAF: up to two.
            /// Only Apple FairPlay, Google Widevine, and Microsoft PlayReady DRM systems are supported. The corresponding SystemIds are:
            /// Apple FairPlay:
            /// 94ce86fb-07ff-4f43-adb8-93d2fa968ca2
            /// Google Widevine:
            /// edef8ba9-79d6-4ace-a3c8-27dcd51d21ed
            /// Microsoft PlayReady:
            /// 9a04f079-9840-4286-ab92-e65be0885f95.</description></item>
            /// </list>
            /// </summary>
            [NameInMap("SystemIds")]
            [Validation(Required=false)]
            public List<string> SystemIds { get; set; }

            /// <summary>
            /// <para>The service URL of the DRM key provider. Specify this parameter based on the provider&quot;s integration plan when configuring DRM encryption.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://drm.example.com/getcontent">https://drm.example.com/getcontent</a></para>
            /// </summary>
            [NameInMap("Url")]
            [Validation(Required=false)]
            public string Url { get; set; }

        }

        /// <summary>
        /// <para>The manifest name. The value must match the regular expression [A-Za-z0-9_]+ and be up to 128 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>index</para>
        /// </summary>
        [NameInMap("ManifestName")]
        [Validation(Required=false)]
        public string ManifestName { get; set; }

        /// <summary>
        /// <para>The duration of each segment, in seconds. The actual segment duration is rounded to the nearest multiple of the source segment duration. Valid values: 1 to 30.</para>
        /// 
        /// <b>Example:</b>
        /// <para>6</para>
        /// </summary>
        [NameInMap("SegmentDuration")]
        [Validation(Required=false)]
        public long? SegmentDuration { get; set; }

        /// <summary>
        /// <para>The packaging output stream selection configuration.</para>
        /// </summary>
        [NameInMap("StreamSelection")]
        [Validation(Required=false)]
        public VodPackagingConfigStreamSelection StreamSelection { get; set; }
        public class VodPackagingConfigStreamSelection : TeaModel {
            /// <summary>
            /// <para>The maximum video stream bitrate, in bps.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1000000000</para>
            /// </summary>
            [NameInMap("MaxVideoBitsPerSecond")]
            [Validation(Required=false)]
            public long? MaxVideoBitsPerSecond { get; set; }

            /// <summary>
            /// <para>The minimum video stream bitrate, in bps.</para>
            /// 
            /// <b>Example:</b>
            /// <para>100000</para>
            /// </summary>
            [NameInMap("MinVideoBitsPerSecond")]
            [Validation(Required=false)]
            public long? MinVideoBitsPerSecond { get; set; }

            /// <summary>
            /// <para>The stream sorting rules. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>ORIGINAL: Keeps the input ordinal numbers.</description></item>
            /// <item><description>VIDEO_BITRATE_ASCENDING: Sorts by video stream bitrate in ascending order.</description></item>
            /// <item><description>VIDEO_BITRATE_DESCENDING: Sorts by video stream bitrate in descending order.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>ORIGINAL</para>
            /// </summary>
            [NameInMap("StreamOrder")]
            [Validation(Required=false)]
            public string StreamOrder { get; set; }

        }

    }

}
