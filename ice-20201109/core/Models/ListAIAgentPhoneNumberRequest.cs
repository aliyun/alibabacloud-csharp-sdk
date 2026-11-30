// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class ListAIAgentPhoneNumberRequest : TeaModel {
        /// <summary>
        /// <para>The phone number. Specify this parameter to directly query the corresponding number.</para>
        /// 
        /// <b>Example:</b>
        /// <para>139xxxxxxxxx</para>
        /// </summary>
        [NameInMap("Number")]
        [Validation(Required=false)]
        public string Number { get; set; }

        /// <summary>
        /// <para>The page number. Default value: 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public long? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries per page. Default value: 50. Maximum value: 100.</para>
        /// 
        /// <b>Example:</b>
        /// <para>50</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public long? PageSize { get; set; }

        /// <summary>
        /// <para>The status of the target phone number. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>1: Activation in progress.</para>
        /// </description></item>
        /// <item><description><para>2: Normal.</para>
        /// </description></item>
        /// <item><description><para>3: Unregistering.</para>
        /// </description></item>
        /// <item><description><para>4: Unregistered.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public int? Status { get; set; }

    }

}
