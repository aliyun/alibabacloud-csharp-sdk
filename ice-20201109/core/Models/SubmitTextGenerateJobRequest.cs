// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class SubmitTextGenerateJobRequest : TeaModel {
        /// <summary>
        /// <para>The description of the task. The description can be up to 1,024 bytes in length and must be encoded in UTF-8.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Test Description</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The generation configuration. When Type is set to Title or MarketingCopy, you must specify the following fields:</para>
        /// <list type="bullet">
        /// <item><description>keywords: the keywords used to generate the title or marketing copy. Required.</description></item>
        /// <item><description>textLength: the word count of the generated copy. Valid values: 5 to 1000. The actual word count of the generated copy may be slightly less than or equal to this value, but will not exceed it. Required.</description></item>
        /// <item><description>targetCount: the number of copies to generate. Valid values: 1 to 1000. Required.</description></item>
        /// </list>
        /// <para>When Type is set to StoryboardScript, you must specify the following field:</para>
        /// <list type="bullet">
        /// <item><description>originText: the original copy used to generate the storyboard script. Required.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;keywords&quot;:&quot;New store cake,Animal cream&quot;,&quot;textLength&quot;:100,&quot;targetCount&quot;:3} or {&quot;originText&quot;: &quot;A new cake shop has opened on the street,Selling cream cakes,Fruit cake,Bread,Muffins, etc..A coffee shop has opened across from the cake shop,An endless stream of customers.&quot;}</para>
        /// </summary>
        [NameInMap("GenerateConfig")]
        [Validation(Required=false)]
        public string GenerateConfig { get; set; }

        /// <summary>
        /// <para>The title of the task.</para>
        /// <list type="bullet">
        /// <item><description><para>The length cannot exceed 128 bytes.</para>
        /// </description></item>
        /// <item><description><para>The title must be encoded in UTF-8.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Test Title</para>
        /// </summary>
        [NameInMap("Title")]
        [Validation(Required=false)]
        public string Title { get; set; }

        /// <summary>
        /// <para>The type of the task. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>MarketingCopy: marketing copy</description></item>
        /// <item><description>Title: short video title</description></item>
        /// <item><description>StoryboardScript: storyboard script generated from copy</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>MarketingCopy</para>
        /// </summary>
        [NameInMap("Type")]
        [Validation(Required=false)]
        public string Type { get; set; }

        /// <summary>
        /// <para>The custom settings in JSON format. The length cannot exceed 512 bytes. <a href="https://help.aliyun.com/document_detail/451631.html">Custom callback URL configuration</a> is supported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;NotifyAddress&quot;:&quot;<a href="http://xx.xx.xxx%22%7D">http://xx.xx.xxx&quot;}</a></para>
        /// </summary>
        [NameInMap("UserData")]
        [Validation(Required=false)]
        public string UserData { get; set; }

    }

}
