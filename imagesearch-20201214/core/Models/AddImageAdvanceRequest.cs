// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ImageSearch20201214.Models
{
    public class AddImageAdvanceRequest : TeaModel {
        /// <summary>
        /// <para>The image category. For more information, see <a href="https://help.aliyun.com/document_detail/179184.html">Category reference</a>.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>For product image search, if you specify a category, the specified category is used. If you do not specify a category, the system predicts the category. You can obtain the predicted category from the response.
        /// &lt;props=&quot;china&quot;&gt;</description></item>
        /// </list>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description><para>For fabric, trademark, generic, furniture and home decor, and industrial hardware image search, the system sets the category to 88888888 regardless of whether you specify a category.</para>
        /// </description></item>
        /// <item><description><para>For generic image search, the system sets the category to 88888888 regardless of whether you specify a category.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>88888888</para>
        /// </summary>
        [NameInMap("CategoryId")]
        [Validation(Required=false)]
        public int? CategoryId { get; set; }

        /// <summary>
        /// <para>Specifies whether to perform subject identification. Default value: true.</para>
        /// <list type="bullet">
        /// <item><description>true: The system performs subject identification and searches based on the identified subject. You can obtain the subject identification result from the response.</description></item>
        /// <item><description>false: The system does not perform subject identification and searches based on the entire image.</description></item>
        /// </list>
        /// <para>&lt;props=&quot;china&quot;&gt;For fabric image search, this parameter is ignored and the system searches based on the entire image.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Crop")]
        [Validation(Required=false)]
        public bool? Crop { get; set; }

        /// <summary>
        /// <para>The custom content. The content can be up to 4,096 characters in length.</para>
        /// <remarks>
        /// <para>This parameter is returned in query results. For example, you can add text such as the image description.</para>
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
        /// If you have already purchased an Image Search instance, you can log on to the <a href="https://imagesearch.console.aliyun.com/">Image Search console</a> to view the instance name.
        /// If you have not purchased an Image Search instance, refer to <a href="https://help.aliyun.com/document_detail/179178.html">Activate the service</a> and <a href="https://help.aliyun.com/document_detail/66569.html">Create an instance</a>.</para>
        /// <remarks>
        /// <para>The instance name is different from the instance ID. Make sure to distinguish between them.</para>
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
        /// <para>The integer attribute. You can use this parameter to filter query results. This parameter is returned in query results.</para>
        /// 
        /// <b>Example:</b>
        /// <para>22</para>
        /// </summary>
        [NameInMap("IntAttr")]
        [Validation(Required=false)]
        public int? IntAttr { get; set; }

        /// <summary>
        /// <para>The integer attribute. You can use this parameter to filter query results. This parameter is returned in query results.</para>
        /// 
        /// <b>Example:</b>
        /// <para>22</para>
        /// </summary>
        [NameInMap("IntAttr2")]
        [Validation(Required=false)]
        public int? IntAttr2 { get; set; }

        /// <summary>
        /// <para>The integer attribute. You can use this parameter to filter query results. This parameter is returned in query results.</para>
        /// 
        /// <b>Example:</b>
        /// <para>33</para>
        /// </summary>
        [NameInMap("IntAttr3")]
        [Validation(Required=false)]
        public int? IntAttr3 { get; set; }

        /// <summary>
        /// <para>The integer attribute. You can use this parameter to filter query results. This parameter is returned in query results.</para>
        /// 
        /// <b>Example:</b>
        /// <para>44</para>
        /// </summary>
        [NameInMap("IntAttr4")]
        [Validation(Required=false)]
        public int? IntAttr4 { get; set; }

        /// <summary>
        /// <para>The image content.</para>
        /// <list type="bullet">
        /// <item><description>The image size cannot exceed 4 MB.</description></item>
        /// <item><description>Supported image formats: PNG, JPG, JPEG, BMP, GIF, WEBP, TIFF, and PPM.</description></item>
        /// <item><description>The transmission timeout period cannot exceed 5 seconds.
        /// &lt;props=&quot;china&quot;&gt;</description></item>
        /// <item><description>If the service type is product image search, generic image search, furniture and home decor image search, or industrial hardware image search, the width and height of the image must be greater than or equal to 100 pixels and less than or equal to 4,096 pixels.
        ///   If the service type is trademark image search, the width and height of the image must be greater than or equal to 200 pixels and less than 4,096 pixels.
        ///  If the service type is fabric image search, the width and height of the image must be greater than or equal to 448 pixels and less than or equal to 4,096 pixels.</description></item>
        /// </list>
        /// <para>&lt;props=&quot;intl&quot;&gt;</para>
        /// <list type="bullet">
        /// <item><description><para>If the service type is product image search or generic image search, the width and height of the image must be greater than or equal to 100 pixels and less than or equal to 4,096 pixels.</para>
        /// </description></item>
        /// <item><description><para>The image cannot contain rotation information.</para>
        /// </description></item>
        /// </list>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description><b>Call the operation by using an SDK:</b></description></item>
        /// </list>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>If you use SDK V3, you do not need to specify the PicContent parameter. The SDK encapsulates this parameter into the PicContentObject parameter and automatically converts it to Base64 encoding. For specific examples, refer to <a href="https://help.aliyun.com/document_detail/179188.html">SDK for Java</a>.</description></item>
        /// <item><description>The SDK does not support passing an image URL directly. SDK V3 provides an alternative method to upload an image by URL. For specific examples, refer to <a href="https://help.aliyun.com/document_detail/179188.html">SDK for Java</a>.</description></item>
        /// <item><description><b>Call the operation by using the Alibaba Cloud OpenAPI portal:</b><list type="bullet">
        /// <item><description>If you use the <b>2019-03-25</b> version, specify the <b>Base64</b> encoding of the image in the <b>PicContent</b> parameter.</description></item>
        /// <item><description>If you use the <b>2020-12-14</b> version, click Upload in the <b>PicContent</b> parameter to upload the image directly.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>AAAANSUhEUgAAAPcAAAEVCAYAAAA8d3NuAAAAAXNSR0IArs......RK5CYII=</para>
        /// </summary>
        [NameInMap("PicContent")]
        [Validation(Required=false)]
        public Stream PicContentObject { get; set; }

        /// <summary>
        /// <para>The image name. The name can be up to 256 characters in length.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>The combination of ProductId and PicName uniquely identifies an image.</description></item>
        /// </list>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>If you add images with the same ProductId and PicName multiple times, the last added image overwrites the previously added images.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2092061_1.jpg</para>
        /// </summary>
        [NameInMap("PicName")]
        [Validation(Required=false)]
        public string PicName { get; set; }

        /// <summary>
        /// <para>The product ID. The ID can be up to 256 characters in length.</para>
        /// <remarks>
        /// <para>A product can have multiple images.</para>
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
        /// <para>The subject area of the image. The format is <c>x1,x2,y1,y2</c>, where <c>x1,y1</c> specifies the upper-left corner and <c>x2,y2</c> specifies the lower-right corner.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>If you specify the Region parameter, the system searches based on the specified region regardless of the value of the Crop parameter.
        /// &lt;props=&quot;china&quot;&gt;</description></item>
        /// </list>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description><para>For fabric image search, this parameter is ignored and the system searches based on the entire image.</para>
        /// </description></item>
        /// <item><description><para>The Region parameter is unitless and is marked based on the width and height of the image in pixels. If the image is scaled, the value of the Region parameter must be scaled proportionally.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>280,486,232,351</para>
        /// </summary>
        [NameInMap("Region")]
        [Validation(Required=false)]
        public string Region { get; set; }

        /// <summary>
        /// <para>The string attribute. The attribute can be up to 128 characters in length. You can use this parameter to filter query results. This parameter is returned in query results.</para>
        /// <remarks>
        /// <para>Special characters such as \¥$&amp;% are not supported.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>ss</para>
        /// </summary>
        [NameInMap("StrAttr")]
        [Validation(Required=false)]
        public string StrAttr { get; set; }

        /// <summary>
        /// <para>The string attribute. The attribute can be up to 128 characters in length. You can use this parameter to filter query results. This parameter is returned in query results.</para>
        /// <remarks>
        /// <para>Special characters such as \¥$&amp;% are not supported.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>ss</para>
        /// </summary>
        [NameInMap("StrAttr2")]
        [Validation(Required=false)]
        public string StrAttr2 { get; set; }

        /// <summary>
        /// <para>The string attribute. The attribute can be up to 128 characters in length. You can use this parameter to filter query results. This parameter is returned in query results.</para>
        /// <remarks>
        /// <para>Special characters such as \¥$&amp;% are not supported.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>ss</para>
        /// </summary>
        [NameInMap("StrAttr3")]
        [Validation(Required=false)]
        public string StrAttr3 { get; set; }

        /// <summary>
        /// <para>The string attribute. The attribute can be up to 128 characters in length. You can use this parameter to filter query results. This parameter is returned in query results.</para>
        /// <remarks>
        /// <para>Special characters such as \¥$&amp;% are not supported.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>ss</para>
        /// </summary>
        [NameInMap("StrAttr4")]
        [Validation(Required=false)]
        public string StrAttr4 { get; set; }

    }

}
