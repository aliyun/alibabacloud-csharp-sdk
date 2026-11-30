// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class GetMediaInfoRequest : TeaModel {
        /// <summary>
        /// <para>The expiration time of the returned file signature, in seconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3600</para>
        /// </summary>
        [NameInMap("AuthTimeout")]
        [Validation(Required=false)]
        public long? AuthTimeout { get; set; }

        /// <summary>
        /// <para>The URL of the media asset to be queried in the corresponding system. The media asset must be registered in the IMS content library and attached to an IMS media ID before use.</para>
        /// <list type="bullet">
        /// <item><description>OSS URLs: Two formats are supported:</description></item>
        /// </list>
        /// <para>http(s)://example-bucket.oss-cn-shanghai.aliyuncs.com/example.mp4 or</para>
        /// <para>oss://example-bucket/example.mp4. In this format, the default OSS region is the same as the service registration area.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="http://example-bucket.oss-cn-shanghai.aliyuncs.com/example.mp4">http://example-bucket.oss-cn-shanghai.aliyuncs.com/example.mp4</a></para>
        /// </summary>
        [NameInMap("InputURL")]
        [Validation(Required=false)]
        public string InputURL { get; set; }

        /// <summary>
        /// <para>The IMS media asset ID. If this parameter is empty, InputURL must be specified.</para>
        /// 
        /// <b>Example:</b>
        /// <para><b><b>20b48fb04483915d4f2cd8ac</b></b></para>
        /// </summary>
        [NameInMap("MediaId")]
        [Validation(Required=false)]
        public string MediaId { get; set; }

        /// <summary>
        /// <para>The type of the media asset file URL returned in the response. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>oss: Returns an OSS URL. This is the default value.</para>
        /// </description></item>
        /// <item><description><para>cdn: Returns a CDN URL. A CDN URL is returned only when the media asset is imported from ApsaraVideo VOD and an accelerated domain name is configured in ApsaraVideo VOD.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>cdn</para>
        /// </summary>
        [NameInMap("OutputType")]
        [Validation(Required=false)]
        public string OutputType { get; set; }

        /// <summary>
        /// <para>Specifies whether to return detailed information for the corresponding media asset fields. Supported fields:</para>
        /// <para>AiRoughData.StandardSmartTagJob: Specifies whether to return detailed tagging results if the media asset has been submitted for tag analysis.</para>
        /// <list type="bullet">
        /// <item><description><para>Default value: false. The task result is returned as a URL.</para>
        /// </description></item>
        /// <item><description><para>true: The task result is returned as text.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;AiRoughData.StandardSmartTagJob&quot;: false}</para>
        /// </summary>
        [NameInMap("ReturnDetailedInfo")]
        [Validation(Required=false)]
        public string ReturnDetailedInfo { get; set; }

    }

}
