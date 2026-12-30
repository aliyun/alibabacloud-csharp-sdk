// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Imm20200930.Models
{
    public class CreateDecodeBlindWatermarkTaskShrinkRequest : TeaModel {
        /// <summary>
        /// <para>A parameter from the legacy DecodeBlindWatermark operation. The quality of the output image. Valid values: 70 to 100. Default value: 90.</para>
        /// <para>A higher quality value results in a larger image size and better watermark extraction quality.</para>
        /// 
        /// <b>Example:</b>
        /// <para>90</para>
        /// </summary>
        [NameInMap("ImageQuality")]
        [Validation(Required=false)]
        public int? ImageQuality { get; set; }

        /// <summary>
        /// <para>A parameter from the legacy DecodeBlindWatermark operation. The watermark algorithm model. Valid values: FFT, FFT_FULL, DWT, and DWT_IBG. Default value: FFT.</para>
        /// <para>If this parameter is left empty, the new version is used. Otherwise, the legacy version is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>FFT</para>
        /// </summary>
        [NameInMap("Model")]
        [Validation(Required=false)]
        public string Model { get; set; }

        /// <summary>
        /// <para>The message notification configuration. For more information, click Notification. For the format of asynchronous notification messages, see <a href="https://help.aliyun.com/document_detail/2743997.html">Asynchronous notification message format</a>.</para>
        /// </summary>
        [NameInMap("Notification")]
        [Validation(Required=false)]
        public string NotificationShrink { get; set; }

        /// <summary>
        /// <para>A parameter from the legacy DecodeBlindWatermark operation. The OSS URI of the image before the blind watermark is added.</para>
        /// <para>You do not need to set this parameter when the Model parameter is set to DWT or DWT_IBG.</para>
        /// <para>The OSS URL format is <c>oss://&lt;bucket&gt;/&lt;object&gt;</c>, where <c>&lt;bucket&gt;</c> is the name of the OSS bucket that resides in the same region as the current project, and <c>&lt;object&gt;</c> is the full path of the file including the file name extension.</para>
        /// 
        /// <b>Example:</b>
        /// <para>oss://imm-test/testcases/watermarktestbefore.jpg</para>
        /// </summary>
        [NameInMap("OriginalImageURI")]
        [Validation(Required=false)]
        public string OriginalImageURI { get; set; }

        /// <summary>
        /// <para>The name of the project. For more information, see <a href="https://help.aliyun.com/document_detail/478153.html">Create a project</a>.</para>
        /// <remarks>
        /// <para>Notice: The project name must be the same as the one used when adding the blind watermark (<a href="https://help.aliyun.com/document_detail/2743655.html">EncodeBlindWatermark</a>). Otherwise, the extraction fails.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>immtest</para>
        /// </summary>
        [NameInMap("ProjectName")]
        [Validation(Required=false)]
        public string ProjectName { get; set; }

        /// <summary>
        /// <para>The OSS URL of the image.</para>
        /// <para>The OSS URL format is <c>oss://&lt;bucket&gt;/&lt;object&gt;</c>, where <c>&lt;bucket&gt;</c> is the name of the OSS bucket that resides in the same region as the current project, and <c>&lt;object&gt;</c> is the full path of the file including the file name extension.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>oss://target/sampleobject.jpg</para>
        /// </summary>
        [NameInMap("SourceURI")]
        [Validation(Required=false)]
        public string SourceURI { get; set; }

        /// <summary>
        /// <para>The extraction level of the watermark, which controls the extraction precision. A higher level increases the processing time but improves the extraction quality. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>low</description></item>
        /// <item><description>medium</description></item>
        /// <item><description>high</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>low</para>
        /// </summary>
        [NameInMap("StrengthLevel")]
        [Validation(Required=false)]
        public string StrengthLevel { get; set; }

        /// <summary>
        /// <para>A parameter from the legacy DecodeBlindWatermark operation. The OSS URI where the image is saved after the blind watermark is extracted.</para>
        /// <para>The OSS URL format is <c>oss://&lt;bucket&gt;/&lt;object&gt;</c>, where <c>&lt;bucket&gt;</c> is the name of the OSS bucket that resides in the same region as the current project, and <c>&lt;object&gt;</c> is the full path of the file including the file name extension.</para>
        /// 
        /// <b>Example:</b>
        /// <para>oss://target/targetobject.jpg</para>
        /// </summary>
        [NameInMap("TargetURI")]
        [Validation(Required=false)]
        public string TargetURI { get; set; }

        /// <summary>
        /// <para>The user-defined data. This data is returned in asynchronous message notifications to help you associate and process the notifications in your system. The maximum length is 2,048 bytes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test-data</para>
        /// </summary>
        [NameInMap("UserData")]
        [Validation(Required=false)]
        public string UserData { get; set; }

        /// <summary>
        /// <para>The type of the embedded watermark. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>text</description></item>
        /// </list>
        /// <para>Image watermarks are not supported. Therefore, you can only set this parameter to text.</para>
        /// 
        /// <b>Example:</b>
        /// <para>text</para>
        /// </summary>
        [NameInMap("WatermarkType")]
        [Validation(Required=false)]
        public string WatermarkType { get; set; }

    }

}
