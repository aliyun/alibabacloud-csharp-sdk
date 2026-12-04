// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ImageSearch20201214.Models
{
    public class DeleteImageRequest : TeaModel {
        /// <summary>
        /// <para>The filter condition. The supported operators for int_attr are greater than (&gt;), greater than or equal to (&gt;=), less than (&lt;), less than or equal to (&lt;=), and equal to (=). The supported operators for str_attr are equal to (=) and not equal to (!=). You can use AND and OR to connect multiple conditions.
        /// Examples:</para>
        /// <list type="bullet">
        /// <item><description>int_attr &gt;= 100.</description></item>
        /// <item><description>str_attr != &quot;value1&quot;.</description></item>
        /// <item><description>int_attr = 1000 AND str_attr = &quot;value1&quot;.<remarks>
        /// <para>The filter condition can be up to 4,096 characters in length.</para>
        /// </remarks>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>int_attr=1000 AND str_attr=&quot;value1&quot;</para>
        /// </summary>
        [NameInMap("Filter")]
        [Validation(Required=false)]
        public string Filter { get; set; }

        /// <summary>
        /// <para>The name of the Image Search instance. The name can be up to 20 characters in length.
        /// If you have already purchased an Image Search instance, you can log on to the <a href="https://imagesearch.console.aliyun.com/">Image Search console</a> to view the instance name.
        /// If you have not purchased an Image Search instance, refer to <a href="https://help.aliyun.com/document_detail/179178.html">Activate the service</a> and <a href="https://help.aliyun.com/document_detail/66569.html">Create an instance</a>.</para>
        /// <remarks>
        /// <para>The instance name is not the instance ID. The instance name must be unique within a region. Make sure to distinguish between them when you use them.</para>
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
        /// <para>Specifies whether to delete images based on the Filter field.</para>
        /// <remarks>
        /// <ol>
        /// <item><description>If this parameter is set to true, images are deleted based on Filter or Filter and ProductId, and Filter is required. 2. If this parameter is set to false, images are deleted based on ProductId or ProductId and PicName, and ProductId is required.</description></item>
        /// </ol>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("IsDeleteByFilter")]
        [Validation(Required=false)]
        public bool? IsDeleteByFilter { get; set; }

        /// <summary>
        /// <para>The image name.</para>
        /// <list type="bullet">
        /// <item><description>If you do not specify this parameter, all images under the specified ProductId are deleted.</description></item>
        /// <item><description>If you specify this parameter, the image specified by ProductId and PicName is deleted.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>2092061_1.jpg</para>
        /// </summary>
        [NameInMap("PicName")]
        [Validation(Required=false)]
        public string PicName { get; set; }

        /// <summary>
        /// <para>The product ID.</para>
        /// <remarks>
        /// <ol>
        /// <item><description>A product can have multiple images. 2. If the IsDeleteByFilter field is set to false, this field is required.</description></item>
        /// </ol>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>2092061_1</para>
        /// </summary>
        [NameInMap("ProductId")]
        [Validation(Required=false)]
        public string ProductId { get; set; }

    }

}
