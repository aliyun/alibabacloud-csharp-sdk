// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class AssociateProjectToImageRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the image to associate with the workspace. Only custom images of the current tenant are supported. You can call the <a href="https://api.aliyun.com/document/dataworks-public/2024-05-18/ListImages">ListImages</a> operation, select the target image where <c>Official=false</c> in <c>PagingInfo.ImageList[]</c>, and use the <c>Id</c> from the same record.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Custom_image_xxxx_xxxx</para>
        /// </summary>
        [NameInMap("Id")]
        [Validation(Required=false)]
        public string Id { get; set; }

        /// <summary>
        /// <para>The project ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100000001</para>
        /// </summary>
        [NameInMap("ProjectId")]
        [Validation(Required=false)]
        public long? ProjectId { get; set; }

    }

}
