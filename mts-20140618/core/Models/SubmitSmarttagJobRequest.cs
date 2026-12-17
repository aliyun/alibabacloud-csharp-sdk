// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Mts20140618.Models
{
    public class SubmitSmarttagJobRequest : TeaModel {
        /// <summary>
        /// <para>The description of the video content. The description supports Chinese characters, English letters, digits, and hyphens (-). It cannot start with a special character and cannot exceed 1 KB in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example content ****</para>
        /// </summary>
        [NameInMap("Content")]
        [Validation(Required=false)]
        public string Content { get; set; }

        /// <summary>
        /// <para><b>[Deprecated]</b></para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="http://exampleBucket.oss-cn-shanghai.aliyuncs.com/mps-test/ai-tag.mp4">http://exampleBucket.oss-cn-shanghai.aliyuncs.com/mps-test/ai-tag.mp4</a></para>
        /// </summary>
        [NameInMap("ContentAddr")]
        [Validation(Required=false)]
        public string ContentAddr { get; set; }

        /// <summary>
        /// <para><b>[Deprecated]</b></para>
        /// 
        /// <b>Example:</b>
        /// <para>application/zip</para>
        /// </summary>
        [NameInMap("ContentType")]
        [Validation(Required=false)]
        public string ContentType { get; set; }

        [NameInMap("Input")]
        [Validation(Required=false)]
        public string Input { get; set; }

        /// <summary>
        /// <para>The callback URL. Only HTTP and HTTPS URLs are supported.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://example.com/endpoint/aliyun/ai?id=76401125000">https://example.com/endpoint/aliyun/ai?id=76401125000</a>***</para>
        /// </summary>
        [NameInMap("NotifyUrl")]
        [Validation(Required=false)]
        public string NotifyUrl { get; set; }

        [NameInMap("OwnerAccount")]
        [Validation(Required=false)]
        public string OwnerAccount { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        /// <summary>
        /// <para>The additional request parameters, which are represented as a JSON string. Example: <c>{&quot;needAsrData&quot;:true, &quot;needOcrData&quot;:false}</c>. Field descriptions:</para>
        /// <list type="bullet">
        /// <item><description><para>needAsrData: a Boolean value that specifies whether to include the original automatic speech recognition (ASR) result in the analysis result. Default value: false. Valid values: true.</para>
        /// </description></item>
        /// <item><description><para>needOcrData: a Boolean value that specifies whether to include the original optical character recognition (OCR) result in the analysis result. Default value: false. Valid values: true.</para>
        /// </description></item>
        /// <item><description><para>needMetaData: a Boolean value that specifies whether to include metadata in the analysis result. Default value: false. Valid values: true.</para>
        /// </description></item>
        /// <item><description><para>nlpParams: a JSON object that specifies the input parameters of the natural language processing (NLP) operator. Default value: empty (the NLP operator is not used). For more information, see the supplementary description of request parameters.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;needAsrData&quot;:true, &quot;needOcrData&quot;:false, &quot;nlpParams&quot;:{&quot;sourceLanguage&quot;:&quot;cn&quot;}}</para>
        /// </summary>
        [NameInMap("Params")]
        [Validation(Required=false)]
        public string Params { get; set; }

        /// <summary>
        /// <para>The ID of the MPS queue, which is used to differentiate business scenarios and bind message notifications. You can obtain the ID by choosing <b>MPS Console</b> &gt; <b>Global Settings</b> &gt; <b>MPS Queues</b>. You can leave this parameter empty or set it to a space to use the default MPS queue. The default concurrency of the default MPS queue is 10. To increase the concurrency, submit a <a href="https://ia.aliyun.com/home?channel=ticket&mark=console-home">ticket</a>.</para>
        /// <remarks>
        /// <para>MPS queues can only be created in the background. For related query and update operations, see <a href="https://help.aliyun.com/document_detail/188374.html">Update an MPS queue</a>.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("PipelineId")]
        [Validation(Required=false)]
        public string PipelineId { get; set; }

        /// <summary>
        /// <para>The priority of the job in its corresponding MPS queue. Valid values: 0 to 9. A value of 0 indicates the highest priority, and a value of 9 indicates the lowest priority. Default value: 5.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5</para>
        /// </summary>
        [NameInMap("Priority")]
        [Validation(Required=false)]
        public string Priority { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

        /// <summary>
        /// <para>The ID of the template, which is used to specify the analysis algorithm. Related operations: see <a href="https://help.aliyun.com/document_detail/602910.html">Add a template</a>, <a href="https://help.aliyun.com/document_detail/187770.html">Query templates</a>, <a href="https://help.aliyun.com/document_detail/187776.html">Update a template</a>, and <a href="https://help.aliyun.com/document_detail/187775.html">Delete a template</a>.</para>
        /// <para>You can also use public templates:</para>
        /// <list type="bullet">
        /// <item><description>NLP analysis: public-nlp</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>39f8e0bc005e4f309379701645f4****</para>
        /// </summary>
        [NameInMap("TemplateId")]
        [Validation(Required=false)]
        public string TemplateId { get; set; }

        /// <summary>
        /// <para>The title of the video. The title supports Chinese characters, English letters, digits, and hyphens (-). It cannot start with a special character and cannot exceed 256 bytes in length.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example-title-****</para>
        /// </summary>
        [NameInMap("Title")]
        [Validation(Required=false)]
        public string Title { get; set; }

        /// <summary>
        /// <para>The custom data that is passed through in the callback notification. The data cannot exceed 1 KB in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;key&quot;:&quot;value&quot;}</para>
        /// </summary>
        [NameInMap("UserData")]
        [Validation(Required=false)]
        public string UserData { get; set; }

    }

}
