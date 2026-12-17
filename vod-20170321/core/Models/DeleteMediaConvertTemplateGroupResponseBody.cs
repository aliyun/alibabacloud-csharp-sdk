// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Vod20170321.Models
{
    public class DeleteMediaConvertTemplateGroupResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of transcoding template IDs in the request that do not belong to the transcoding template group. This parameter is returned only when templates are deleted one by one (ForceDelGroup=false) and invalid template IDs exist.</para>
        /// </summary>
        [NameInMap("NonExistTranscodeTemplateIds")]
        [Validation(Required=false)]
        public List<string> NonExistTranscodeTemplateIds { get; set; }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>25818875-5F78-4AF6-D7393642CA58****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
