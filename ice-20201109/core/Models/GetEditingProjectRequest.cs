// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class GetEditingProjectRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the cloud editing project.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para><b><b>fb2101bf24b2754cb318787dc</b></b></para>
        /// </summary>
        [NameInMap("ProjectId")]
        [Validation(Required=false)]
        public string ProjectId { get; set; }

        /// <summary>
        /// <para>The identifier of the request source. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>OpenAPI: Default value. No timeline conversion is performed.</description></item>
        /// <item><description>WebSDK: If this value is specified, the project timeline is automatically converted to the frontend style, and the associated media assets in the timeline are bound to the project for preview in the frontend WebSDK.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>WebSDK</para>
        /// </summary>
        [NameInMap("RequestSource")]
        [Validation(Required=false)]
        public string RequestSource { get; set; }

    }

}
