// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Polardb20170801.Models
{
    public class CreateApplicationResponseBody : TeaModel {
        /// <summary>
        /// <para>The application ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pa-********************</para>
        /// </summary>
        [NameInMap("ApplicationId")]
        [Validation(Required=false)]
        public string ApplicationId { get; set; }

        /// <summary>
        /// <para>The list of subcomponents.</para>
        /// </summary>
        [NameInMap("Components")]
        [Validation(Required=false)]
        public List<CreateApplicationResponseBodyComponents> Components { get; set; }
        public class CreateApplicationResponseBodyComponents : TeaModel {
            /// <summary>
            /// <para>The subcomponent ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>pac-********************</para>
            /// </summary>
            [NameInMap("ComponentId")]
            [Validation(Required=false)]
            public string ComponentId { get; set; }

        }

        /// <summary>
        /// <para>The application description.</para>
        /// 
        /// <b>Example:</b>
        /// <para>myapp</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The name of the model space. This parameter is returned when the model space is formally created and used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pms-app01a2b3c4d5e6f7</para>
        /// </summary>
        [NameInMap("ModelSpaceName")]
        [Validation(Required=false)]
        public string ModelSpaceName { get; set; }

        /// <summary>
        /// <para>The generated order ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2148126708*****</para>
        /// </summary>
        [NameInMap("OrderId")]
        [Validation(Required=false)]
        public string OrderId { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3E5CD764-FCCA-5C9C-838E-20E0DE84B2AF</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the resources are sufficient. This parameter is returned only when DryRun is set to true.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("ResourceAvailable")]
        [Validation(Required=false)]
        public bool? ResourceAvailable { get; set; }

        /// <summary>
        /// <para>The ID of the resource group.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rg-********************</para>
        /// </summary>
        [NameInMap("ResourceGroupId")]
        [Validation(Required=false)]
        public string ResourceGroupId { get; set; }

        /// <summary>
        /// <para>Indicates whether the model space is used. This parameter is returned during a dry run.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("UseModelSpace")]
        [Validation(Required=false)]
        public bool? UseModelSpace { get; set; }

    }

}
