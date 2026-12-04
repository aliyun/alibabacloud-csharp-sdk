// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ImageSearch20201214.Models
{
    public class UpdateImageRequest : TeaModel {
        /// <summary>
        /// <para>The custom content. The content can be up to 4,096 characters in length.</para>
        /// <remarks>
        /// <para>This field is returned when you call the &quot;&lt;props=&quot;china&quot;&gt;<a href="https://help.aliyun.com/document_detail/202282.html">Search by image</a>&lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/zh/image-search/latest/updateimage">Search by image</a>&quot; operation. For example, you can add text such as the image description.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>zidingyi</para>
        /// </summary>
        [NameInMap("CustomContent")]
        [Validation(Required=false)]
        public string CustomContent { get; set; }

        /// <summary>
        /// <para>The name of the Image Search instance. The name can be up to 20 characters in length.
        /// If you have purchased an Image Search instance, log on to the <a href="https://imagesearch.console.aliyun.com/">Image Search console</a> to view the instance name.
        /// If you have not purchased an Image Search instance, refer to <a href="https://help.aliyun.com/document_detail/179178.html">Activate the service</a> and <a href="https://help.aliyun.com/document_detail/66569.html">Create an instance</a>.</para>
        /// <remarks>
        /// <para>The instance name is not the instance ID. Distinguish between them when using this parameter.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>demoinstance1</para>
        /// </summary>
        [NameInMap("InstanceName")]
        [Validation(Required=false)]
        public string InstanceName { get; set; }

        /// <summary>
        /// <para>The integer attribute. This attribute can be used to filter query results and is returned in the response.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("IntAttr")]
        [Validation(Required=false)]
        public int? IntAttr { get; set; }

        /// <summary>
        /// <para>The integer attribute. This attribute can be used to filter query results and is returned in the response.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("IntAttr2")]
        [Validation(Required=false)]
        public int? IntAttr2 { get; set; }

        /// <summary>
        /// <para>The integer attribute. This attribute can be used to filter query results and is returned in the response.</para>
        /// 
        /// <b>Example:</b>
        /// <para>33</para>
        /// </summary>
        [NameInMap("IntAttr3")]
        [Validation(Required=false)]
        public int? IntAttr3 { get; set; }

        /// <summary>
        /// <para>The integer attribute. This attribute can be used to filter query results and is returned in the response.</para>
        /// 
        /// <b>Example:</b>
        /// <para>33</para>
        /// </summary>
        [NameInMap("IntAttr4")]
        [Validation(Required=false)]
        public int? IntAttr4 { get; set; }

        /// <summary>
        /// <para>The image name. The name can be up to 256 characters in length.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>An image is uniquely identified by a ProductId and a PicName. The ProductId and PicName cannot be modified.</description></item>
        /// </list>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>If you add multiple images with the same ProductId and PicName, the last added image overwrites the previously added images.</description></item>
        /// <item><description>If you do not specify PicName, the image information is modified based on the ProductId.</description></item>
        /// <item><description>If you specify PicName, the image information is modified based on the ProductId and PicName.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>namexxx.jpg</para>
        /// </summary>
        [NameInMap("PicName")]
        [Validation(Required=false)]
        public string PicName { get; set; }

        /// <summary>
        /// <para>The product ID. The ID can be up to 256 characters in length.</para>
        /// <remarks>
        /// <para>A product can have multiple images. Customize the parameter value based on your business requirements. Examples: Shirt001 and Pants002.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2092061_1</para>
        /// </summary>
        [NameInMap("ProductId")]
        [Validation(Required=false)]
        public string ProductId { get; set; }

        /// <summary>
        /// <para>The string attribute. The attribute can be up to 128 characters in length. This attribute can be used to filter query results and is returned in the response.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ss</para>
        /// </summary>
        [NameInMap("StrAttr")]
        [Validation(Required=false)]
        public string StrAttr { get; set; }

        /// <summary>
        /// <para>The string attribute. The attribute can be up to 128 characters in length. This attribute can be used to filter query results and is returned in the response.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test</para>
        /// </summary>
        [NameInMap("StrAttr2")]
        [Validation(Required=false)]
        public string StrAttr2 { get; set; }

        /// <summary>
        /// <para>The string attribute. The attribute can be up to 128 characters in length. This attribute can be used to filter query results and is returned in the response.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ss</para>
        /// </summary>
        [NameInMap("StrAttr3")]
        [Validation(Required=false)]
        public string StrAttr3 { get; set; }

        /// <summary>
        /// <para>The string attribute. The attribute can be up to 128 characters in length. This attribute can be used to filter query results and is returned in the response.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ss</para>
        /// </summary>
        [NameInMap("StrAttr4")]
        [Validation(Required=false)]
        public string StrAttr4 { get; set; }

    }

}
