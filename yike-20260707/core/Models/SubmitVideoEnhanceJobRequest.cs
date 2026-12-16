// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Yike20260707.Models
{
    public class SubmitVideoEnhanceJobRequest : TeaModel {
        /// <summary>
        /// <para>The height of the output resolution in pixels. Valid values: 240 to 1920. This parameter must be used together with Width and cannot be specified together with TargetShortEdge.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1080</para>
        /// </summary>
        [NameInMap("Height")]
        [Validation(Required=false)]
        public int? Height { get; set; }

        /// <summary>
        /// <para>The input video configuration. The value is a JSON string that contains the following fields:</para>
        /// <list type="bullet">
        /// <item><description>Type: the input type. Valid values: <c>OSS</c> (an OSS storage path) and <c>Media</c> (a media asset ID).</description></item>
        /// <item><description>Media: the OSS path or media asset ID.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Type&quot;:&quot;OSS&quot;,&quot;Media&quot;:&quot;oss://bucket/path.mp4&quot;} 
        /// {&quot;Type&quot;:&quot;Media&quot;,&quot;Media&quot;:&quot;<Media asset ID>&quot;}</para>
        /// </summary>
        [NameInMap("Input")]
        [Validation(Required=false)]
        public string Input { get; set; }

        /// <summary>
        /// <para>The job parameters. The value is a JSON string that contains the following fields:</para>
        /// <list type="bullet">
        /// <item><description>OutputFormat: the output format. Valid values: <c>mp4</c> and <c>mov</c>.</description></item>
        /// <item><description>EncodeParams: the encoding parameters. This is an object that contains the following fields: Codec (the codec, valid values: <c>H264</c> and <c>H265</c>) and Bitrate (the target bitrate in Mbit/s, valid values: 1 to 100).</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{ &quot;EncodeParams&quot;: {&quot;Codec&quot;: &quot;H265&quot;,&quot;Bitrate&quot;: 5 },&quot;OutputFormat&quot;:&quot;mov“}</para>
        /// </summary>
        [NameInMap("JobParams")]
        [Validation(Required=false)]
        public string JobParams { get; set; }

        /// <summary>
        /// <para>The enhancement model. Set the value to <c>WonderVSR-Pro</c>, which is the proprietary generative enhancement model of Wanjing Yike.</para>
        /// 
        /// <b>Example:</b>
        /// <para>WonderVSR-Pro</para>
        /// </summary>
        [NameInMap("Model")]
        [Validation(Required=false)]
        public string Model { get; set; }

        /// <summary>
        /// <para>The name of the task.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The output configuration. The value is a JSON string that contains the following fields:</para>
        /// <list type="bullet">
        /// <item><description>Type: the output type, which specifies the storage destination for the generated result. Valid values: <c>Auto</c> (automatically registers the result as a media asset in Wanjing Yike) and <c>OSS</c> (a custom Alibaba Cloud OSS path).</description></item>
        /// <item><description>Media: the OSS path. This field is required when Type is set to <c>OSS</c>.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Type&quot;:&quot;Auto&quot;} 
        /// {&quot;Type&quot;:&quot;OSS&quot;,&quot;Media&quot;:&quot;oss://bucket/path.mp4&quot;}</para>
        /// </summary>
        [NameInMap("Output")]
        [Validation(Required=false)]
        public string Output { get; set; }

        /// <summary>
        /// <para>The target short edge of the resolution. Valid values: <c>720</c> and <c>1080</c>.</para>
        /// <remarks>
        /// <para>This parameter is required if Width and Height are not specified. In this case, the system automatically calculates the output Width and Height based on the aspect ratio of the input video.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>720</para>
        /// </summary>
        [NameInMap("TargetShortEdge")]
        [Validation(Required=false)]
        public int? TargetShortEdge { get; set; }

        /// <summary>
        /// <para>The custom user data. The value is a JSON string that is returned as-is in the callback result.
        /// The system reserves the NotifyAddress field, which specifies the callback URL. The system sends a callback request to this URL after the task is completed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;NotifyAddress&quot;: &quot;<a href="http://xxx.callback.url%22%7D">http://xxx.callback.url&quot;}</a></para>
        /// </summary>
        [NameInMap("UserData")]
        [Validation(Required=false)]
        public string UserData { get; set; }

        /// <summary>
        /// <para>The width of the output resolution in pixels. Valid values: 240 to 1920. This parameter must be used together with Height and cannot be specified together with TargetShortEdge.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1920</para>
        /// </summary>
        [NameInMap("Width")]
        [Validation(Required=false)]
        public int? Width { get; set; }

    }

}
