// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class GetAlertRuleTemplateRequest : TeaModel {
        /// <summary>
        /// <para>The numeric ID of the alert rule template. The value must be an integer greater than 0. You must specify at least one of id and uuid. If both are specified and uuid is not empty, the query is performed based on uuid.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1234567890</para>
        /// </summary>
        [NameInMap("id")]
        [Validation(Required=false)]
        public long? Id { get; set; }

        /// <summary>
        /// <para>The language identifier. This parameter is optional. The language of the returned content is based on the text stored in the template.</para>
        /// 
        /// <b>Example:</b>
        /// <para>zh-CN</para>
        /// </summary>
        [NameInMap("lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

        /// <summary>
        /// <para>The unique identifier of the alert rule template, which corresponds to the returned data.uuid. You must specify at least one of id and uuid. If both are specified and uuid is not empty, the query is performed based on uuid.</para>
        /// 
        /// <b>Example:</b>
        /// <para>template-6f3a2d10-9c48-4b7e-8a63-5d2c0e71f924</para>
        /// </summary>
        [NameInMap("uuid")]
        [Validation(Required=false)]
        public string Uuid { get; set; }

    }

}
