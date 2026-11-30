// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Green20220302.Models
{
    public class MultiModalGuardWsRequest : TeaModel {
        /// <summary>
        /// <para>The model type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>LLM</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>LLM</para>
        /// </summary>
        [NameInMap("ModelType")]
        [Validation(Required=false)]
        public string ModelType { get; set; }

        /// <summary>
        /// <para>The protocol type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>OpenAI</description></item>
        /// <item><description>DashScope</description></item>
        /// <item><description>Anthropic</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>DashScope</para>
        /// </summary>
        [NameInMap("ProtocolType")]
        [Validation(Required=false)]
        public string ProtocolType { get; set; }

        /// <summary>
        /// <para>The moderation service category. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>query_security_check_pro: Pro edition of AI input content security detection.</description></item>
        /// <item><description>response_security_check_pro: Pro edition of AI-generated content security detection.</description></item>
        /// <item><description>img_query_security_check: AIGC input image security detection.</description></item>
        /// <item><description>img_response_security_check: AIGC output image security detection.</description></item>
        /// <item><description>text_img_mix_guard: Multimodal (text and image) hybrid security detection.</description></item>
        /// <item><description>file_security_sync_check: AIGC input or output file security detection.</description></item>
        /// <item><description>text_file_sec_sync_check: Multimodal (text and file) real-time security detection.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>query_security_check_pro</para>
        /// </summary>
        [NameInMap("Service")]
        [Validation(Required=false)]
        public string Service { get; set; }

        /// <summary>
        /// <para>The parameter set required for the moderation service, in JSON string format. Different service types correspond to different input fields: text detection uses content (String, the text content to be detected); image detection uses imageUrls (JSONArray, the list of image URLs to be detected); and file detection uses fileUrls (JSONArray, the list of file URLs to be detected).</para>
        /// 
        /// <b>Example:</b>
        /// <list type="bullet">
        /// <item><description><para>Text:
        /// {
        /// &quot;content&quot;: &quot;test&quot;
        /// }</para>
        /// </description></item>
        /// <item><description><para>Image:
        /// {
        /// &quot;imageUrls&quot;: [&quot;<a href="https://example.com/image.png%22%5D">https://example.com/image.png&quot;]</a>
        /// }</para>
        /// </description></item>
        /// <item><description><para>File:
        /// {
        /// &quot;fileUrls&quot;: [&quot;<a href="https://example.com/file.pdf%22%5D">https://example.com/file.pdf&quot;]</a>
        /// }</para>
        /// </description></item>
        /// </list>
        /// </summary>
        [NameInMap("ServiceParameters")]
        [Validation(Required=false)]
        public string ServiceParameters { get; set; }

    }

}
