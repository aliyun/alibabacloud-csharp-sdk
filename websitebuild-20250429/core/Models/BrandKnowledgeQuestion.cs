// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WebsiteBuild20250429.Models
{
    public class BrandKnowledgeQuestion : TeaModel {
        /// <summary>
        /// <para>The full question used for monitoring.</para>
        /// 
        /// <b>Example:</b>
        /// <para>How to select enterprise software?</para>
        /// </summary>
        [NameInMap("Prompt")]
        [Validation(Required=false)]
        public string Prompt { get; set; }

        /// <summary>
        /// <para>The purpose of the monitoring issue.</para>
        /// 
        /// <b>Example:</b>
        /// <para>NORMAL</para>
        /// </summary>
        [NameInMap("Purpose")]
        [Validation(Required=false)]
        public string Purpose { get; set; }

        /// <summary>
        /// <para>The optional GEO question type. This field is empty if it is not recorded in history.</para>
        /// 
        /// <b>Example:</b>
        /// <para>product_comparison</para>
        /// </summary>
        [NameInMap("QuestionType")]
        [Validation(Required=false)]
        public string QuestionType { get; set; }

        /// <summary>
        /// <para>The topic of the monitoring issue.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Product selection</para>
        /// </summary>
        [NameInMap("Topic")]
        [Validation(Required=false)]
        public string Topic { get; set; }

    }

}
