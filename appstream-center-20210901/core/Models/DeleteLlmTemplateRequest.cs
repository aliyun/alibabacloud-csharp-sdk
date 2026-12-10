// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Appstream_center20210901.Models
{
    public class DeleteLlmTemplateRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the model to be deleted. You can call the <a href="~~ListLlmTemplates~~">ListLlmTemplates</a> operation to obtain the ID. Use the <c>LlmTemplateId</c> of the specific model, and do not use the model group ID or provider template ID.</para>
        /// <para>The model must exist and be manageable by the current account. If the model has been deleted or does not exist, <c>LlmTemplate.NotFound</c> is returned. For the procedure to handle default models, see the operation description.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>llmt-xxxx</para>
        /// </summary>
        [NameInMap("LlmTemplateId")]
        [Validation(Required=false)]
        public string LlmTemplateId { get; set; }

        /// <summary>
        /// <para>The ID of the target business group. This parameter is required when you remove an intelligent gear, and optional when you remove a Wuying directory model or intelligent routing. If specified, only model templates in the current group are matched.</para>
        /// 
        /// <b>Example:</b>
        /// <para>mt-xxxxxxxx</para>
        /// </summary>
        [NameInMap("ModelTemplateId")]
        [Validation(Required=false)]
        public string ModelTemplateId { get; set; }

    }

}
