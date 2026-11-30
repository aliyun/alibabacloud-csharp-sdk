// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cloudauth20190307.Models
{
    public class DeleteFaceVerifyResultRequest : TeaModel {
        /// <summary>
        /// <para>The unique identifier for ID Verification.</para>
        /// 
        /// <b>Example:</b>
        /// <para>shae18209d29ce4e8ba252caae98ab15</para>
        /// </summary>
        [NameInMap("CertifyId")]
        [Validation(Required=false)]
        public string CertifyId { get; set; }

        /// <summary>
        /// <para>Specifies whether the deletion relies on the data retrieved from the corresponding verification process. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>Y: Yes. To successfully delete the related data, you must have obtained the processing result by calling the DescribeFaceVerify operation.</description></item>
        /// <item><description>N: No. This is the default value. You can directly set this parameter to N when you use the server-only API integration mode.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Y</para>
        /// </summary>
        [NameInMap("DeleteAfterQuery")]
        [Validation(Required=false)]
        public string DeleteAfterQuery { get; set; }

    }

}
