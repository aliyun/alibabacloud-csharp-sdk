// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ImageSearch20201214.Models
{
    public class SearchImageByPicAdvanceRequest : TeaModel {
        /// <summary>
        /// <para>The product category. For more information, see <a href="https://help.aliyun.com/document_detail/179184.html">Category reference</a>.</para>
        /// <list type="bullet">
        /// <item><description>For product image search, if you specify a category, the specified category is used. If you do not specify a category, the system predicts the category. You can obtain the predicted category from the response.
        /// &lt;props=&quot;china&quot;&gt;</description></item>
        /// <item><description>For fabric, trademark, generic furniture and home, and industrial hardware image search, the system sets the category to 88888888 regardless of whether you specify a category.</description></item>
        /// </list>
        /// <para>&lt;props=&quot;intl&quot;&gt;</para>
        /// <list type="bullet">
        /// <item><description>For generic image search, the system sets the category to 88888888 regardless of whether you specify a category.</description></item>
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
        /// <item><description>If you set this parameter to true, the system performs subject identification and searches for images based on the identified subject. You can obtain the subject identification result from the response.</description></item>
        /// <item><description>If you set this parameter to false, the system does not perform subject identification and searches for images based on the entire image.
        /// &lt;props=&quot;china&quot;&gt;</description></item>
        /// <item><description>For fabric image search, this parameter is ignored, and the system searches for images based on the entire image.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Crop")]
        [Validation(Required=false)]
        public bool? Crop { get; set; }

        /// <summary>
        /// <para>Specifies whether to deduplicate data based on the ProductId field during the search.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("DistinctProductId")]
        [Validation(Required=false)]
        public bool? DistinctProductId { get; set; }

        /// <summary>
        /// <para>The filter condition. The int_attr field supports the following operators: in, not in, greater than (&gt;), greater than or equal to (&gt;=), less than (&lt;), less than or equal to (&lt;=), and equal to (=). The str_attr field supports the following operators: in, not in, equal to (=), and not equal to (!=). You can use AND and OR to connect multiple conditions.
        /// Examples:</para>
        /// <list type="bullet">
        /// <item><description>int_attr &gt;= 100</description></item>
        /// <item><description>str_attr != &quot;value1&quot;</description></item>
        /// <item><description>int_attr = 1000 AND str_attr = &quot;value1&quot;</description></item>
        /// </list>
        /// <remarks>
        /// <para>The filter condition can be up to 4,096 characters in length.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>int_attr=1000 AND str_attr=&quot;value1&quot;</para>
        /// </summary>
        [NameInMap("Filter")]
        [Validation(Required=false)]
        public string Filter { get; set; }

        /// <summary>
        /// <para>The name of the Image Search instance. The name can be up to 20 characters in length.
        /// If you have purchased an Image Search instance, you can log on to the <a href="https://imagesearch.console.aliyun.com/">Image Search console</a> to view the instance name.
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
        /// <para>The number of results to return. Valid values: 1 to 100. Default value: 10.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("Num")]
        [Validation(Required=false)]
        public int? Num { get; set; }

        /// <summary>
        /// <para>The image content.</para>
        /// <list type="bullet">
        /// <item><description>The image size cannot exceed 4 MB.</description></item>
        /// <item><description>Supported image formats: PNG, JPG, JPEG, BMP, GIF, WEBP, TIFF, and PPM.</description></item>
        /// <item><description>The transmission timeout period cannot exceed 5 seconds.
        /// &lt;props=&quot;china&quot;&gt;</description></item>
        /// <item><description>If the service type is product image search, generic image search, furniture and home image search, or industrial hardware image search, the image width and height must be between 100 and 4,096 pixels.
        /// If the service type is trademark image search, the image width and height must be between 200 and 4,096 pixels.
        /// If the service type is fabric image search, the image width and height must be between 448 and 4,096 pixels.</description></item>
        /// </list>
        /// <para>&lt;props=&quot;intl&quot;&gt;</para>
        /// <list type="bullet">
        /// <item><description><para>If the service type is product image search or generic image search, the image width and height must be between 100 and 4,096 pixels.</para>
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
        /// <item><description>If you use the V3 SDK, you do not need to specify the PicContent parameter. The SDK encapsulates this parameter into the PicContentObject parameter and automatically converts it to Base64 encoding. For specific examples, refer to <a href="https://help.aliyun.com/document_detail/179188.html">Java SDK</a>.</description></item>
        /// <item><description>The SDK does not support passing an image URL directly. The V3 SDK provides an alternative method to upload an image by URL. For specific examples, refer to <a href="https://help.aliyun.com/document_detail/179188.html">Java SDK</a>.</description></item>
        /// <item><description><b>Call the operation by using the Alibaba Cloud OpenAPI portal:</b><list type="bullet">
        /// <item><description>If you use the <b>2019-03-25</b> version, enter the <b>Base64</b> encoding of the image in the <b>PicContent</b> parameter.</description></item>
        /// <item><description>If you use the <b>2020-12-14</b> version, click to upload the image directly in the <b>PicContent</b> parameter.</description></item>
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
        /// <para>The subject area of the image. The format is <c>x1,x2,y1,y2</c>, where <c>x1,y1</c> represents the upper-left corner and <c>x2,y2</c> represents the lower-right corner.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>If you specify the Region parameter, the system searches for images based on the specified region regardless of the value of the Crop parameter.
        /// &lt;props=&quot;china&quot;&gt;</description></item>
        /// </list>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>For fabric image search, this parameter is ignored, and the system searches for images based on the entire image.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>280,486,232,351</para>
        /// </summary>
        [NameInMap("Region")]
        [Validation(Required=false)]
        public string Region { get; set; }

        /// <summary>
        /// <para>The similarity score threshold. If you specify this parameter, only the information about images whose similarity scores are greater than or equal to the threshold is returned. Valid values: 0.00 to 1.00. The value can be accurate to two decimal places. Default value: 0.00.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0.50</para>
        /// </summary>
        [NameInMap("ScoreThreshold")]
        [Validation(Required=false)]
        public string ScoreThreshold { get; set; }

        /// <summary>
        /// <para>The starting position of the results to return. Valid values: 0 to 499. Default value: 0.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("Start")]
        [Validation(Required=false)]
        public int? Start { get; set; }

    }

}
