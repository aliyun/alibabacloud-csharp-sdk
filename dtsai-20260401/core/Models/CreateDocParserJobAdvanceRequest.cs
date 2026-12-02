// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DtsAI20260401.Models
{
    public class CreateDocParserJobAdvanceRequest : TeaModel {
        /// <summary>
        /// <para>The agent name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>codex</para>
        /// </summary>
        [NameInMap("AgentName")]
        [Validation(Required=false)]
        public string AgentName { get; set; }

        /// <summary>
        /// <para>The language hint for Automatic Speech Recognition (ASR). Valid values: auto, zh, and en. Default value: auto. When auto is used, the language field in the result is empty.</para>
        /// 
        /// <b>Example:</b>
        /// <para>zh</para>
        /// </summary>
        [NameInMap("AsrLanguage")]
        [Validation(Required=false)]
        public string AsrLanguage { get; set; }

        /// <summary>
        /// <para>Specifies whether to output segmented audio clips to OSS. Default value: true.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("AudioClipOutput")]
        [Validation(Required=false)]
        public bool? AudioClipOutput { get; set; }

        /// <summary>
        /// <para>The audio chunk window duration in seconds. This parameter takes effect only for pure audio. Valid values: 10 to 600. If this parameter is passed in a video request, an InvalidParameter error is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("AudioWindowSeconds")]
        [Validation(Required=false)]
        public int? AudioWindowSeconds { get; set; }

        /// <summary>
        /// <para>Specifies whether to generate a one-sentence summary for each segment. Default value: true.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("ChunkSummary")]
        [Validation(Required=false)]
        public bool? ChunkSummary { get; set; }

        /// <summary>
        /// <para>Specifies whether to extract the table of contents and section structure of the document. Default value: false.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("DocumentStructure")]
        [Validation(Required=false)]
        public bool? DocumentStructure { get; set; }

        /// <summary>
        /// <para>The format of the input file. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>pdf</b>: PDF file.</para>
        /// </description></item>
        /// <item><description><para><b>docx</b>: Word document (DOCX format).</para>
        /// </description></item>
        /// <item><description><para><b>doc</b>: Word document (DOC format).</para>
        /// </description></item>
        /// <item><description><para><b>pptx</b>: PowerPoint presentation (PPTX format).</para>
        /// </description></item>
        /// <item><description><para><b>ppt</b>: PowerPoint presentation (PPT format).</para>
        /// </description></item>
        /// <item><description><para><b>txt</b>: Plain text file.</para>
        /// </description></item>
        /// <item><description><para><b>md</b>: Markdown file.</para>
        /// </description></item>
        /// <item><description><para><b>png</b>: PNG image.</para>
        /// </description></item>
        /// <item><description><para><b>jpg</b>: JPG image.</para>
        /// </description></item>
        /// <item><description><para><b>jpeg</b>: JPEG image.</para>
        /// </description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pdf</para>
        /// </summary>
        [NameInMap("FileFormat")]
        [Validation(Required=false)]
        public string FileFormat { get; set; }

        /// <summary>
        /// <para>The name of the file. The name must include the file name extension.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>document.pdf</para>
        /// </summary>
        [NameInMap("FileName")]
        [Validation(Required=false)]
        public string FileName { get; set; }

        /// <summary>
        /// <para>The HTTP or HTTPS URL of the file to be parsed.</para>
        /// <remarks>
        /// <para>SDKs in various languages also provide the <c>CreateDocParserJobAdvance</c> method, which allows you to directly pass a local file stream (such as InputStream in Java) without uploading the file to OSS and constructing a FileUrl in advance. When you use the Advance method, use the <c>FileUrlObject</c> parameter (file stream) instead of the <c>FileUrl</c> parameter (URL string), and keep other request parameters unchanged. The SDK automatically performs the following operations:</para>
        /// <ol>
        /// <item><description>Obtains temporary OSS upload credentials.</description></item>
        /// <item><description>Uploads the file stream directly to OSS.</description></item>
        /// <item><description>Calls the CreateDocParserJob operation by using the generated OSS URL.</description></item>
        /// </ol>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://xxx.oss-cn-beijing.aliyuncs.com/document.pdf?Expires=xxx&OSSAccessKeyId=xxx&Signature=xxx">https://xxx.oss-cn-beijing.aliyuncs.com/document.pdf?Expires=xxx&amp;OSSAccessKeyId=xxx&amp;Signature=xxx</a></para>
        /// </summary>
        [NameInMap("FileUrl")]
        [Validation(Required=false)]
        public Stream FileUrlObject { get; set; }

        /// <summary>
        /// <para>Specifies whether to output the original images of keyframes to OSS. This parameter takes effect only for videos. Default value: true. The media references in the result are oss:// protocol addresses, and the caller must have OSS permissions to read them.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("FrameOutput")]
        [Validation(Required=false)]
        public bool? FrameOutput { get; set; }

        /// <summary>
        /// <para>Specifies whether to generate a global summary for the entire media. Default value: true.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("GlobalSummary")]
        [Validation(Required=false)]
        public bool? GlobalSummary { get; set; }

        /// <summary>
        /// <para>The image hosting mode. Valid values: ignore, base64, placeholder, and oss. Default value: oss. In oss mode, image links are returned in the body text.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ignore</para>
        /// </summary>
        [NameInMap("ImageMode")]
        [Validation(Required=false)]
        public string ImageMode { get; set; }

        /// <summary>
        /// <para>Specifies whether to generate image understanding text. Valid values: full and none. Default value: full.</para>
        /// 
        /// <b>Example:</b>
        /// <para>full</para>
        /// </summary>
        [NameInMap("ImageUnderstanding")]
        [Validation(Required=false)]
        public string ImageUnderstanding { get; set; }

        /// <summary>
        /// <para>The media chunk interval in seconds. This parameter takes effect only for videos. It specifies the duration of each segment in seconds when the interval strategy is used. Valid values: 5 to 600.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("MediaChunkIntervalSeconds")]
        [Validation(Required=false)]
        public int? MediaChunkIntervalSeconds { get; set; }

        /// <summary>
        /// <para>The chunking strategy. This parameter takes effect only for videos. Valid values: scene and interval. Default value: scene. In scene mode, the video is chunked by scene. In interval mode, the video is chunked at fixed intervals.</para>
        /// 
        /// <b>Example:</b>
        /// <para>scene</para>
        /// </summary>
        [NameInMap("MediaChunkStrategy")]
        [Validation(Required=false)]
        public string MediaChunkStrategy { get; set; }

        /// <summary>
        /// <para>The number of frames extracted per minute. This parameter takes effect only for videos. Valid values: 0 to 30. A value of 0 indicates that the dynamic frame budget is disabled.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("MediaFramesPerMinute")]
        [Validation(Required=false)]
        public double? MediaFramesPerMinute { get; set; }

        /// <summary>
        /// <para>The maximum media frame budget. This parameter takes effect only for videos. It specifies the upper limit of the frame budget. Valid values: 1 to 600. If the lower limit is also set, the lower limit cannot be greater than the upper limit.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("MediaMaxFrameBudget")]
        [Validation(Required=false)]
        public int? MediaMaxFrameBudget { get; set; }

        /// <summary>
        /// <para>The minimum media frame budget. This parameter takes effect only for videos. It specifies the lower limit of the frame budget. Valid values: 1 to 600. If the upper limit is also set, the lower limit cannot be greater than the upper limit.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100</para>
        /// </summary>
        [NameInMap("MediaMinFrameBudget")]
        [Validation(Required=false)]
        public int? MediaMinFrameBudget { get; set; }

        /// <summary>
        /// <para>The OSS file URL.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://pop-file-upload-cn-beijing.oss-cn-beijing.aliyuncs.com/121852226">https://pop-file-upload-cn-beijing.oss-cn-beijing.aliyuncs.com/121852226</a>****</para>
        /// </summary>
        [NameInMap("OssFileUrl")]
        [Validation(Required=false)]
        public string OssFileUrl { get; set; }

        /// <summary>
        /// <para>The output format of the parsing result. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>markdown</b>: Markdown format.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>markdown</para>
        /// </summary>
        [NameInMap("OutputFormat")]
        [Validation(Required=false)]
        public string OutputFormat { get; set; }

        /// <summary>
        /// <para>The parsing scene. This parameter takes effect only for document and image parsing. Valid values: general and formula_ocr. Default value: general. In formula_ocr mode, full-page OCR is performed, and formulas are output in LaTeX format.</para>
        /// 
        /// <b>Example:</b>
        /// <para>formula_ocr</para>
        /// </summary>
        [NameInMap("ParseScene")]
        [Validation(Required=false)]
        public string ParseScene { get; set; }

        /// <summary>
        /// <para>The region ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-beijing</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>Reserved for system use. You do not need to specify this parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{}</para>
        /// </summary>
        [NameInMap("Reserved")]
        [Validation(Required=false)]
        public Dictionary<string, object> Reserved { get; set; }

        /// <summary>
        /// <para>The response mode. Valid values: async and sync. Default value: async. In async mode, only the JobId is returned, and the caller must poll for the result. In sync mode, the parsing result is returned synchronously within the same request. For more information, see the response description below.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sync</para>
        /// </summary>
        [NameInMap("ResponseMode")]
        [Validation(Required=false)]
        public string ResponseMode { get; set; }

        /// <summary>
        /// <para>The result return method. Valid values: content and url. Default value: content. In content mode, the Markdown body text is returned. In url mode, a temporary OSS download URL is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>content</para>
        /// </summary>
        [NameInMap("ResultType")]
        [Validation(Required=false)]
        public string ResultType { get; set; }

        /// <summary>
        /// <para>The table format. Valid values: html and markdown. Default value: markdown.</para>
        /// 
        /// <b>Example:</b>
        /// <para>html</para>
        /// </summary>
        [NameInMap("TableFormat")]
        [Validation(Required=false)]
        public string TableFormat { get; set; }

    }

}
