// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Vod20170321.Models
{
    public class DeleteMediaConvertTemplateGroupRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to delete the entire transcoding template group. Valid values: <b>true</b>: deletes the entire transcoding template group. This is the default value. <b>false</b>: deletes only the transcoding templates specified in <b>TranscodeTemplateIdList</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("ForceDelGroup")]
        [Validation(Required=false)]
        public string ForceDelGroup { get; set; }

        /// <summary>
        /// <para>The ID of the transcoding template group. Only letters, digits, underscores (_), and hyphens (-) are supported.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4c71a339fe52b4fa6f4527****</para>
        /// </summary>
        [NameInMap("TranscodeTemplateGroupId")]
        [Validation(Required=false)]
        public string TranscodeTemplateGroupId { get; set; }

        /// <summary>
        /// <para>The list of IDs of the transcoding templates to be deleted. Separate multiple IDs with commas (,). A maximum of 20 IDs are supported. This parameter is required when <b>ForceDelGroup</b> is set to <b>false</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>e0d1a64b2e5f3c8a9b0c1d2e3f4051****,4c71a339fe52b4fa6f4527****</para>
        /// </summary>
        [NameInMap("TranscodeTemplateIdList")]
        [Validation(Required=false)]
        public string TranscodeTemplateIdList { get; set; }

    }

}
